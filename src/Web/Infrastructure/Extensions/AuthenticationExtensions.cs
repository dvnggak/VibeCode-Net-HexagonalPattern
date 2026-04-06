// -----------------------------------------------------------------------------------
// Filename: AuthenticationExtensions.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using NetCa.Web.Infrastructure.Handlers;
using NetCa.Web.Services;
using OpenIddict.Validation.AspNetCore;

namespace NetCa.Web.Infrastructure.Extensions;

/// <summary>
/// AuthenticationExtensions
/// </summary>
public static class AuthenticationExtensions
{
    /// <summary>
    /// UseAuthenticationHandler
    /// </summary>
    /// <param name="builder"></param>
    public static void UseAuthenticationHandler(this WebApplication builder)
    {
        var logger = builder.Services.GetRequiredService<ILogger<AuthenticationHandlerMiddleware>>();
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Activating authentication");
        }

        builder.UseAuthentication();
        builder.UseAuthorization();

        if (builder.Environment.EnvironmentName != "Test")
        {
            builder.UseMiddleware<AuthenticationHandlerMiddleware>();
        }
        else
        {
            builder.UseMiddleware<AuthenticationLocalHandlerMiddleware>();
        }
    }

    /// <summary>
    /// AddPermissions
    /// </summary>
    /// <param name="services"></param>
    /// <param name="appSetting"></param>
    public static void AddPermissions(this IServiceCollection services, AppSetting appSetting)
    {
        services.AddOpenIddict()
            .AddValidation(options =>
            {
                options.SetIssuer(new Uri(appSetting.AuthorizationServer.Address));
                options.AddAudiences(appSetting.AuthorizationServer.Audiences);

                options.UseIntrospection()
                    .SetClientId(appSetting.AuthorizationServer.ClientId)
                    .SetClientSecret(appSetting.AuthorizationServer.ClientSecret ?? "");

                options.UseSystemNetHttp();
                options.UseAspNetCore();
            });

        services.AddAuthentication(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

        services.AddAuthorization(options =>
        {
            var policy = appSetting.AuthorizationServer.Policy;
            policy.ForEach(
                p => options.AddPolicy(p?.Name ?? "", pol => pol.Requirements.Add(new Permission(p?.Name ?? "")))
            );
        });

        services.AddSingleton<
            IAuthorizationPolicyProvider,
            UserAuthorizationPolicyProviderService
        >();

        services.AddSingleton<IAuthorizationHandler, UserAuthorizationHandlerService>();
    }

    /// <summary>
    /// AddLocalPermissions
    /// </summary>
    /// <param name="services"></param>
    public static void AddLocalPermissions(this IServiceCollection services)
    {
        services
            .AddAuthentication(options =>
            {
                options.DefaultScheme = LocalAuthenticationHandler.AuthScheme;
                options.DefaultAuthenticateScheme = LocalAuthenticationHandler.AuthScheme;
                options.DefaultChallengeScheme = LocalAuthenticationHandler.AuthScheme;
            })
            .AddScheme<AuthenticationSchemeOptions, LocalAuthenticationHandler>(
                LocalAuthenticationHandler.AuthScheme,
                _ => { }
            );
        services.AddAuthorization();
    }
}
