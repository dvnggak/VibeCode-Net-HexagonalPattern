// -----------------------------------------------------------------------------------
// Filename: FastEndpointsConfigurationExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Globalization;
using NetCa.Web.Models;
using NSwag.AspNetCore;
using NSwag.Generation.Processors.Security;

namespace NetCa.Web.Exstensions;

/// <summary>
/// Extension methods to configure FastEndpoints and query-parameter-based API versioning.
/// </summary>
public static class FastEndpointsConfigurationExtensions
{
    /// <summary>
    /// Adds FastEndpoints services and Swagger document registration.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <param name="appSetting">Application settings source.</param>
    /// <param name="enableSwagger">Enable Swagger registration when true.</param>
    public static void AddFastEndpointsConfigured(
        this IServiceCollection services,
        AppSetting? appSetting,
        bool enableSwagger = true)
    {
        services.Configure<RouteOptions>(options => { options.LowercaseUrls = true; });
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.FullName != null &&
                        a.FullName.StartsWith("NetCa.Modules", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        services.AddFastEndpoints(o =>
        {
            if (assemblies.Length > 0)
            {
                o.Assemblies = assemblies;
            }
        });
        if (!enableSwagger)
        {
            return;
        }

        // Document for all versions
        services.SwaggerDocument(o =>
        {
            o.DocumentSettings = s =>
            {
                s.DocumentName = "latest";
                s.Title = $"{appSetting?.App.Title}";
                s.Version = "latest";
                s.Description = "API endpoints";
                ConfigureSwaggerSecurity(s, appSetting);
            };

            o.EnableJWTBearerAuth = false;
        });
    }

    private static void ConfigureSwaggerSecurity(
        NSwag.Generation.AspNetCore.AspNetCoreOpenApiDocumentGeneratorSettings s, AppSetting? appSetting)
    {
        // Add Idempotency-Key header to Swagger operations
        s.OperationProcessors.Add(new Infrastructure.Handlers.IdempotencyOperationProcessor());

        // Add api-version query parameter to all Swagger operations
        s.OperationProcessors.Add(new Infrastructure.Handlers.ApiVersionOperationProcessor());

        if (appSetting?.OAuth2 is { } oauth2)
        {
            var baseAddress = oauth2.Address.TrimEnd('/');
            var scheme = new OpenApiSecurityScheme
            {
                Description = "OAuth2 Authorization Code flow with PKCE",
                Type = OpenApiSecuritySchemeType.OAuth2,
                Name = "Authorization",
                In = OpenApiSecurityApiKeyLocation.Header,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        TokenUrl = $"{baseAddress}{oauth2.TokenUrl}",
                        AuthorizationUrl = $"{baseAddress}{oauth2.AuthorizationUrl}",
                        Scopes = oauth2.Scopes
                    }
                }
            };
            s.AddSecurity("oauth2", [], scheme);
            s.OperationProcessors.Add(new AspNetCoreOperationSecurityScopeProcessor("oauth2"));
        }

        s.PostProcess = document =>
        {
            document.Info.Contact = new OpenApiContact
            {
                Name = appSetting?.App.AppContact.Company, Url = appSetting?.App.AppContact.Uri
            };
        };
    }

    /// <summary>
    /// Enables FastEndpoints with query-parameter-based versioning middleware.
    /// </summary>
    /// <param name="app">Web application.</param>
    /// <param name="appSetting">appSetting.</param>
    /// <param name="allowedVersions">List of allowed API versions.</param>
    /// <param name="versionParamName">Version parameter name (default: api-version).</param>
    /// <param name="enableSwagger">Enable Swagger UI and docs when true.</param>
    /// <param name="deprecatedVersions">Optional list of deprecated API versions to expose via header.</param>
    /// <param name="defaultVersion">Default API version to use if none is provided (default: 1.0).</param>
    public static void UseFastEndpointsConfigured(
        this IApplicationBuilder app,
        AppSetting appSetting,
        IReadOnlyCollection<string>? allowedVersions = null,
        string versionParamName = "api-version",
        bool enableSwagger = true,
        IReadOnlyCollection<string>? deprecatedVersions = null,
        string defaultVersion = "1.0")
    {
        app.Use(async (ctx, next) =>
        {
            if (allowedVersions is not null)
            {
                ctx.Response.Headers["api-supported-versions"] = string.Join(", ", allowedVersions);
            }
            else
            {
                ctx.Response.Headers["api-supported-versions"] = string.Empty;
            }

            if (deprecatedVersions is not null && deprecatedVersions.Count > 0)
            {
                ctx.Response.Headers["api-deprecated-versions"] = string.Join(", ", deprecatedVersions);
            }

            string? v = null;

            // Try primary version parameter
            if (ctx.Request.Query.TryGetValue(versionParamName, out var ver))
            {
                v = ver.ToString().Trim();
            }

            // Fallback to "version" alias if primary not found
            if (string.IsNullOrEmpty(v) && versionParamName != "version" &&
                ctx.Request.Query.TryGetValue("version", out var vAlias))
            {
                v = vAlias.ToString().Trim();
            }

            // Apply default version if still missing
            if (string.IsNullOrEmpty(v))
            {
                v = defaultVersion;
            }

            // Final validation against allowed versions
            if (allowedVersions is not null && !allowedVersions.Contains(v))
            {
                var supportedList = string.Join(", ", allowedVersions);
                var result = Results.Json(
                    JsonApiMapper.BadRequest(
                        "Unsupported API version",
                        $"The requested version '{v}' is not supported. Supported versions: {supportedList}"),
                    contentType: JsonApiMapper.ContentType,
                    statusCode: StatusCodes.Status400BadRequest);
                await result.ExecuteAsync(ctx).ConfigureAwait(false);
                return;
            }

            await next().ConfigureAwait(false);
        });

        app.UseFastEndpoints(c =>
        {
            if (!appSetting.IsEnableAuth)
            {
                c.Endpoints.Configurator = ep => ep.AllowAnonymous();
            }

            c.Errors.ResponseBuilder = (failures, ctx, statusCode) =>
            {
                ctx.Response.ContentType = JsonApiMapper.ContentType;
                var errors = failures
                    .Select(f => new JsonApiError(statusCode.ToString(CultureInfo.InvariantCulture), f.PropertyName, f.ErrorMessage))
                    .ToList();
                var doc = new JsonApiErrorsDocument(errors);
                var meta = JsonApiMapper.CreateErrorMeta(ctx, statusCode);
                return doc with { Meta = meta };
            };
        });

        if (!enableSwagger)
        {
            return;
        }

        app.UseOpenApi(x =>
            x.PostProcess = (document, _) => { document.Schemes = [OpenApiSchema.Https, OpenApiSchema.Http]; }
        );
        app.UseSwaggerUi(settings =>
        {
            settings.Path = "/swagger";
            var oauth = new OAuth2ClientSettings
            {
                ClientId = appSetting.OAuth2.ClientId,
                ClientSecret = appSetting.OAuth2.ClientSecret,
                UsePkceWithAuthorizationCodeGrant = appSetting.OAuth2.IsUsePkce,
                AppName = appSetting.App.Title
            };
            settings.OAuth2Client = oauth;
        });
    }
}
