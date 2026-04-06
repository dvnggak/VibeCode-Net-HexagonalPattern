// -----------------------------------------------------------------------------------
// Filename: UserAuthorizationHandlerService.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using NetCa.Web.Models;

namespace NetCa.Web.Services;

/// <summary>
/// UserAuthorizationHandlerService
/// </summary>
public class UserAuthorizationHandlerService : AuthorizationHandler<Permission>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AppSetting _appSetting;
    private readonly ILogger<UserAuthorizationHandlerService> _logger;

    private static readonly HttpClient HttpClient = new(
        new HttpHandler(new HttpClientHandler())
        {
            UsingCircuitBreaker = true,
            UsingWaitRetry = true,
            RetryCount = 4,
            SleepDuration = 1000
        }
    );

    private static readonly SemaphoreSlim SemaphoreSlim = new(1);
    private static volatile bool _isInitialized;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserAuthorizationHandlerService"/> class.
    /// </summary>
    /// <param name="httpContextAccessor"></param>
    /// <param name="logger"></param>
    /// <param name="appSetting"></param>
    public UserAuthorizationHandlerService(
        IHttpContextAccessor httpContextAccessor,
        ILogger<UserAuthorizationHandlerService> logger,
        AppSetting appSetting
    )
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _appSetting = appSetting;
    }

    private static async Task EnsureInitializedAsync(AppSetting appSetting, ILogger logger)
    {
        if (_isInitialized)
        {
            return;
        }

        await SemaphoreSlim.WaitAsync().ConfigureAwait(false);

        try
        {
            if (_isInitialized)
            {
                return;
            }

            HttpClient.BaseAddress ??= new Uri(appSetting.AuthorizationServer.Address);

            if (!HttpClient.DefaultRequestHeaders.Contains(appSetting.AuthorizationServer.Header))
            {
                HttpClient
                    .DefaultRequestHeaders
                    .Add(
                        appSetting.AuthorizationServer.Header,
                        appSetting.AuthorizationServer.Secret
                    );
            }

            _isInitialized = true;
        }
        catch (Exception e)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.LogError(e, "Error when adding request header: {Message}", e.Message);
            }
        }
        finally
        {
            SemaphoreSlim.Release();
        }
    }

    /// <summary>
    /// HandleRequirementAsync
    /// </summary>
    /// <param name="context"></param>
    /// <param name="requirement"></param>
    /// <returns></returns>
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        Permission requirement
    )
    {
        await EnsureInitializedAsync(_appSetting, _logger).ConfigureAwait(false);

        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("Checking requirement with permission scope '{Name}'", requirement.Name);
        }

        var clientId = _appSetting.AuthorizationServer.ClientId;
        var clientSecret = _appSetting.AuthorizationServer.ClientSecret;
        var audience = _appSetting.AuthorizationServer.Audiences[0];

        var token = _httpContextAccessor.HttpContext
            ?.Request
            .Headers
            .Authorization[0]
            ?.Split("Bearer ")[1];

        const string url = "protocol/openid-connect/token";
        var formContent = new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string?>("client_secret", clientSecret),
                new KeyValuePair<string, string>(
                    "grant_type",
                    IdentityConstants.GrantTypes.UserManagedAccess
                ),
                new KeyValuePair<string, string>("audience", audience),
                new KeyValuePair<string, string>("permission", requirement.Name),
                new KeyValuePair<string, string>("response_mode", "decision")
            ]
        );

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri(HttpClient.BaseAddress + url)
        )
        { Headers = { Authorization = new AuthenticationHeaderValue("Bearer", token) }, Content = formContent, };

        var response = await HttpClient.SendAsync(request).ConfigureAwait(false);

        var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        var success = bool.TryParse(responseString, out var isAuthenticate);

        switch (success)
        {
            case true when response.IsSuccessStatusCode && isAuthenticate:
                if (_logger.IsEnabled(LogLevel.Debug))
                {
                    _logger.LogDebug(
                        "The requirement for the permission scope '{Name}' is allowed",
                        requirement.Name
                    );
                }

                context.Succeed(requirement);
                break;
            case false:
                if (_logger.IsEnabled(LogLevel.Debug))
                {
                    _logger.LogDebug(
                        "Checking requirement with permission scope '{Name}' failed",
                        requirement.Name
                    );
                }

                break;
            default:
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        if (_logger.IsEnabled(LogLevel.Debug))
                        {
                            _logger.LogDebug(
                                "Checking requirement with permission '{Name}' failed with message: {Message}",
                                requirement.Name,
                                responseString
                            );
                        }
                    }
                    else if (!isAuthenticate && _logger.IsEnabled(LogLevel.Debug))
                    {
                        _logger.LogDebug(
                            "The requirement for the permission '{Name}' is not allowed",
                            requirement.Name
                        );
                    }
                }

                break;
        }
    }
}
