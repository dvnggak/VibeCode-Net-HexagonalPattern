using System;
using System.Buffers;
using System.Linq;
using System.Net;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using JsonApiSerializer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MsCbm.Api.Filters;
using MsCbm.Api.Handlers;
using MsCbm.Api.Middlewares;
using MsCbm.Api.Processors;
using MsCbm.Application;
using MsCbm.Application.Common.Extensions;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using MsCbm.Infrastructure;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NJsonSchema.Generation;
using NSwag;
using NSwag.Generation.Processors.Security;
using Serilog;

namespace MsCbm.Api;

/// <summary>
/// Startup
/// </summary>
public class Startup
{
    private IServiceCollection _services;
    private ILogger<Startup> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="Startup"/> class.
    /// </summary>
    /// <param name="configuration"></param>
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
        AppSetting = configuration.Get<AppSetting>();

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }

    /// <summary>
    /// Gets configurartions
    /// </summary>
    /// <value></value>
    public IConfiguration Configuration { get; }

    /// <summary>
    /// Gets or Sets environment
    /// </summary>
    /// <value></value>
    private IWebHostEnvironment Environment { get; set; }

    /// <summary>
    /// Gets AppSetting
    /// </summary>
    /// <value></value>
    private AppSetting AppSetting { get; }

    /// <summary>
    /// ConfigureServices
    /// </summary>
    /// <param name="services"></param>
    public void ConfigureServices(IServiceCollection services)
    {
        Environment = CreateServiceProvider(services).GetService<IWebHostEnvironment>();
        var loggerFactory = CreateServiceProvider(services).GetService<ILoggerFactory>();

        AppLoggingExtensions.LoggerFactory = loggerFactory;
        _logger = AppLoggingExtensions.CreateLogger<Startup>();

        services.AddApplicationInsightsTelemetry();

        services.AddDatabaseDeveloperPageExceptionFilter();

        services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));

        services.AddSingleton(AppSetting);

        services.AddDistributedMemoryCache();

        services.AddMemoryCache();

        services.AddHttpContextAccessor();

        services.AddApplicationServices();

        services.AddInfrastructureServices(Environment, AppSetting);

        services.AddScoped<ApiAuthorizeFilterAttribute>();
        services.AddScoped<ApiDevelopmentFilterAttribute>();

        if (Environment.EnvironmentName == Constants.EnvirontmentNameTest)
            services.AddLocalPermissions(AppSetting);
        else
            services.AddPermissions(AppSetting);

        services.AddMvcCore(options =>
        {
            var serializerSettings = new JsonApiSerializerSettings { NullValueHandling = NullValueHandling.Include };

            var jsonApiFormatter = new NewtonsoftJsonOutputFormatter(serializerSettings, ArrayPool<char>.Shared, new MvcOptions(), new MvcNewtonsoftJsonOptions());
            options.OutputFormatters.RemoveType<NewtonsoftJsonOutputFormatter>();
            options.OutputFormatters.Insert(0, jsonApiFormatter);

            options.EnableEndpointRouting = false;

            options.Filters.Add<ApiExceptionFilterAttribute>();
            options.Filters.Add(new ProducesResponseTypeAttribute(typeof(object), (int)HttpStatusCode.Unauthorized));
            options.Filters.Add(new ProducesResponseTypeAttribute(typeof(object), (int)HttpStatusCode.Forbidden));
            options.Filters.Add(new ProducesResponseTypeAttribute(typeof(object), (int)HttpStatusCode.InternalServerError));
        });

        services.AddRouting(options =>
        {
            options.LowercaseUrls = true;
            options.LowercaseQueryStrings = true;
        });

        services
            .AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                options.SerializerSettings.ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                };
            });

        services.AddFluentValidationClientsideAdapters()
            .AddValidatorsFromAssemblyContaining<IApplicationDbContext>()
            .AddFluentValidationClientsideAdapters();

        services.AddCors();

        services.AddOptions();

        services.AddCompressionHandler();

        services.AddHealthCheck(AppSetting);

        services.AddApiVersioning(
            options =>
            {
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            });
        services.AddVersionedApiExplorer(
            options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
            });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

        services.AddOpenApiDocument(configure =>
        {
            if (Environment?.IsProduction() ?? false)
                configure.OperationProcessors.Insert(0, new MyControllerProcessor());

            configure.Title = AppSetting.App.Title;
            configure.Description = AppSetting.App.Description;
            configure.Version = AppSetting.App.Version;
            configure.AllowNullableBodyParameters = false;
            configure.AllowReferencesWithProperties = true;
            configure.IgnoreObsoleteProperties = true;
            configure.DefaultReferenceTypeNullHandling = ReferenceTypeNullHandling.NotNull;
            configure.AddSecurity("JWT", Enumerable.Empty<string>(), new OpenApiSecurityScheme
            {
                Type = OpenApiSecuritySchemeType.ApiKey,
                Name = "Authorization",
                In = OpenApiSecurityApiKeyLocation.Header,
                Description = "Type into the text box: Bearer {your JWT token}."
            });

            configure.OperationProcessors.Add(new AspNetCoreOperationSecurityScopeProcessor("JWT"));
            configure.PostProcess = document =>
            {
                document.Info.Contact = new OpenApiContact
                {
                    Name = AppSetting.App.AppContact.Company,
                    Email = AppSetting.App.AppContact.Email,
                    Url = AppSetting.App.AppContact.Uri
                };
            };
        });

        _services = services;
    }

    private static ServiceProvider CreateServiceProvider(IServiceCollection services)
    {
        var serviceProvider = services.BuildServiceProvider();
        return serviceProvider;
    }

    /// <summary>
    /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    /// </summary>
    /// <param name="app"></param>
    /// <param name="env"></param>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseMigrationsHandler(env, AppSetting);
        app.UseCorsOriginHandler(AppSetting);

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseMigrationsEndPoint();
            RegisteredServicesPage(app);
        }
        else if (env.IsProduction())
        {
            app.UseHsts();
        }

        app.UseResponseCompression();

        var option = new RewriteOptions();
        option.AddRedirect("^$", "swagger");
        app.UseRewriter(option);

        if (!AppSetting.IsEnableDetailError)
        {
            _logger.LogDebug("Activate exception middleware");
            app.UseCustomExceptionHandler();
        }
        else
        {
            _logger.LogWarning("enable detail error response");
        }

        if (AppSetting.IsEnableAuth)
        {
            _logger.LogInformation("Activate auth middleware");

            if (env.EnvironmentName == "Test")
            {
                app.UseLocalAuthHandler();
            }
            else
            {
                app.UseAuthHandler();
            }
        }
        else
        {
            _logger.LogWarning("Disable Auth middleware");
        }

        app.UseOverrideRequestHandler();

        app.UseOverrideResponseHandler();

        app.UseHealthCheck();

        app.UseOpenApi(x =>
            x.PostProcess = (document, _) =>
            {
                document.Schemes = new[] { OpenApiSchema.Https, OpenApiSchema.Http };
            });

        app.UseSwaggerUi3(settings =>
        {
            settings.Path = "/swagger";
            settings.EnableTryItOut = true;
        });

        app.UseMvc();

        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.All
        });
    }

    private void RegisteredServicesPage(IApplicationBuilder app)
    {
        app.Map("/services", builder => builder.Run(async context =>
        {
            var sb = new StringBuilder();
            sb.Append("<h1>Registered Services</h1>");
            sb.Append("<table><thead>");
            sb.Append("<tr><th>Type</th><th>Lifetime</th><th>Instance</th></tr>");
            sb.Append("</thead><tbody>");
            foreach (var svc in _services)
            {
                sb.Append("<tr>");
                sb.Append($"<td>{svc.ServiceType.FullName}</td>");
                sb.Append($"<td>{svc.Lifetime}</td>");
                sb.Append($"<td>{svc.ImplementationType?.FullName}</td>");
                sb.Append("</tr>");
            }

            sb.Append("</tbody></table>");
            await context.Response.WriteAsync(sb.ToString());
        }));
    }
}