// -----------------------------------------------------------------------------------
// Filename: DependencyInjection.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Behaviours;
using NetCa.Modules.Base.Application.Extensions;
using NetCa.Web.Exstensions;
using NetCa.Web.Infrastructure.Extensions;
using NetCa.Web.Infrastructure.Handler;
using NetCa.Web.Infrastructure.Handlers;
using NetCa.Web.Services;

namespace NetCa.Web;

internal static class DependencyInjection
{
    internal static void AddWebServices(this IServiceCollection services, IWebHostEnvironment environment, AppSetting appSetting)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddSingleton(appSetting);
        services.AddHostedService<MessagingBackgroundService>();
        services.AddTransient<TracingHeaderHandler>();

        if (environment.EnvironmentName == "Test")
        {
            services.AddLocalPermissions();
        }
        else
        {
            services.AddPermissions(appSetting);
        }

        services.AddCors();
        services.AddOptions();
        services.AddCompressionHandler();
        services.AddRequestDecompression();
        services.AddIdentityServices();

        services.AddProblemDetails();
        services.AddExceptionHandler<CustomExceptionHandler>();

        services.AddCommandMiddleware(c =>
        {
            c.Register(
                typeof(LoggingBehavior<,>),
                typeof(UnhandledExceptionBehavior<,>),
                typeof(RequestBehavior<,>),
                typeof(ValidationBehavior<,>),
                typeof(PerformanceBehavior<,>),
                typeof(FallbackBehavior<,>),
                typeof(BulkheadPolicyBehavior<,>),
                typeof(CircuitBreakerPolicyBehavior<,>),
                typeof(RateLimitPolicyBehavior<,>),
                typeof(RetryPolicyBehavior<,>),
                typeof(TimeoutPolicyBehavior<,>),
                typeof(CachingBehavior<,>)
            );
        });

        services.AddModules(environment);

        services.AddWebMappers();

        services.AddFastEndpointsConfigured(appSetting, enableSwagger: !environment.IsProduction());
    }
}
