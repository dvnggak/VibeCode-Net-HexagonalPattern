// ------------------------------------------------------------------------------------
// UserAuthorizationHandlerService.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using MsCbm.Application.Common.Models;

namespace MsCbm.Infrastructure.Services;

/// <summary>
/// UserAuthorizationHandlerService
/// </summary>
public class UserAuthorizationHandlerService : AuthorizationHandler<Permission>
{
    private readonly ILogger<UserAuthorizationHandlerService> _logger;
    private readonly AppSetting _appSetting;

    private static readonly HttpClient _httpClient = new(new HttpHandler(new HttpClientHandler()));

    /// <summary>
    /// Initializes a new instance of the <see cref="UserAuthorizationHandlerService"/> class.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="appSetting"></param>
    public UserAuthorizationHandlerService(ILogger<UserAuthorizationHandlerService> logger, AppSetting appSetting)
    {
        _logger = logger;
        _appSetting = appSetting;

        if (!_httpClient.DefaultRequestHeaders.Contains(Constants.HeaderOcpApimSubscriptionKey))
            _httpClient.DefaultRequestHeaders.Add(_appSetting.AuthorizationServer.Header, _appSetting.AuthorizationServer.Secret);
    }

    /// <summary>
    /// HandleRequirementAsync
    /// </summary>
    /// <param name="context"></param>
    /// <param name="requirement"></param>
    /// <returns></returns>
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, Permission requirement)
    {
        var user = context.User;
        var userId = user.Claims.FirstOrDefault(i => i.Type == ClaimTypes.NameIdentifier)?.Value;
        var clientId = user.Claims.FirstOrDefault(i => i.Type == Constants.ClientId)?.Value;

        var url = new Uri(_appSetting.AuthorizationServer.Gateway + $"/api/authorize/{userId}/{clientId}/{requirement.PermissionName}");
        var response = await _httpClient.GetAsync(url);

        _logger.LogDebug("Response: \n {response}", response.ToString());

        if (response.IsSuccessStatusCode)
            context.Succeed(requirement);
    }
}

/// <summary>
/// Permission
/// </summary>
public class Permission : IAuthorizationRequirement
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Permission"/> class.
    /// </summary>
    /// <param name="permissionName"></param>
    public Permission(string permissionName)
    {
        PermissionName = permissionName;
    }

    /// <summary>
    /// Gets or sets permissionName
    /// </summary>
    /// <value></value>
    public string PermissionName { get; set; }
}