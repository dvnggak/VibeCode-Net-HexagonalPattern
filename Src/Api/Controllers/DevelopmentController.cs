// ------------------------------------------------------------------------------------
// DevelopmentController.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using MsCbm.Api.Filters;
using MsCbm.Application.Common.Exceptions;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using NSwag.Annotations;

namespace MsCbm.Api.Controllers;

/// <summary>
/// Represents RESTful of DevelopmentController
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/development")]
[ServiceFilter(typeof(ApiDevelopmentFilterAttribute))]
public class DevelopmentController : ApiControllerBase<DevelopmentController>
{
    private readonly IUserAuthorizationService _userAuthorizationService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DevelopmentController"/> class.
    /// </summary>
    /// <param name="userAuthorizationService">Set userAuthorizationService to get User's Attributes</param>
    /// <param name="logger">Set logger to perform logging</param>
    /// <returns></returns>
    public DevelopmentController(IUserAuthorizationService userAuthorizationService, ILogger<DevelopmentController> logger)
        : base(logger)
    {
        _userAuthorizationService = userAuthorizationService;
    }

    /// <summary>
    /// Add Permissions
    /// </summary>
    /// <param name="Id"></param>
    /// <param name="ServiceId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("permissions/{Id}")]
    [Produces(Constants.HeaderJson)]
    [SwaggerResponse(HttpStatusCode.OK, typeof(Unit), Description = "Successfully to Add Permissions")]
    [SwaggerResponse(HttpStatusCode.BadRequest, typeof(Unit), Description = Constants.ApiErrorDescription.BadRequest)]
    [SwaggerResponse(HttpStatusCode.Unauthorized, typeof(Unit), Description = Constants.ApiErrorDescription.Unauthorized)]
    [SwaggerResponse(HttpStatusCode.Forbidden, typeof(Unit), Description = Constants.ApiErrorDescription.Forbidden)]
    [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(Unit), Description = Constants.ApiErrorDescription.InternalServerError)]
    public async Task<Unit> AddPermissions([BindRequired] Guid Id, [FromQuery][BindRequired] Guid ServiceId, CancellationToken cancellationToken)
    {
        var controllerActionList = Assembly.GetAssembly(typeof(Startup)).GetTypes()
            .Where(type => typeof(ControllerBase).IsAssignableFrom(type) &&
                type.GetCustomAttributes<ServiceFilterAttribute>().Any(x => x.ServiceType.Equals(typeof(ApiAuthorizeFilterAttribute))) &&
                !type.GetCustomAttributes<ServiceFilterAttribute>().Any(x => x.ServiceType.Equals(typeof(ApiDevelopmentFilterAttribute))))
            .SelectMany(type => type
                .GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public)
                .Where(x => !x.GetCustomAttributes<CompilerGeneratedAttribute>().Any() &&
                    x.GetCustomAttributes<SwaggerResponseAttribute>().Any())
                .Select(x =>
                {
                    var apiVersion = type.GetCustomAttribute<ApiVersionAttribute>().Versions[0]
                        .ToString()
                        .Replace(".0", string.Empty);
                    var urlTemplate = type.GetCustomAttribute<RouteAttribute>().Template;

                    var method = string.Empty;
                    var urlExt = string.Empty;

                    if (x.GetCustomAttribute<HttpGetAttribute>() is var httpAttr && httpAttr != null)
                    {
                        method = "GET";
                        urlExt = httpAttr.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPostAttribute>() is var httpAttr1 && httpAttr1 != null)
                    {
                        method = "POST";
                        urlExt = httpAttr1.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPutAttribute>() is var httpAttr2 && httpAttr2 != null)
                    {
                        method = "PUT";
                        urlExt = httpAttr2.Template;
                    }
                    else if (x.GetCustomAttribute<HttpDeleteAttribute>() is var httpAttr3 && httpAttr3 != null)
                    {
                        method = "DELETE";
                        urlExt = httpAttr3.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPatchAttribute>() is var httpAttr4 && httpAttr4 != null)
                    {
                        method = "PATCH";
                        urlExt = httpAttr4.Template;
                    }

                    urlExt = string.IsNullOrEmpty(urlExt) ? string.Empty : $"/{urlExt}";

                    return new
                    {
                        Controller = type.Name.Replace("Controller", string.Empty).ToLower(),
                        Action = x.Name.ToLower(),
                        Url = $"/{urlTemplate.Replace("{version:apiVersion}", apiVersion)}{urlExt}",
                        Method = method
                    };
                }))
            .OrderBy(x => x.Controller)
            .ThenBy(x => x.Action)
            .ToList();

        var list = new List<PermissionDto>();
        foreach (var item in controllerActionList)
        {
            list.Add(new PermissionDto
            {
                ServiceId = ServiceId,
                PermissionCode = $"{item.Controller}_{item.Action}",
                Path = item.Url,
                PostStatus = item.Method.Equals("POST") ? true : null,
                GetStatus = item.Method.Equals("GET") ? true : null,
                PutStatus = item.Method.Equals("PUT") ? true : null,
                DeleteStatus = item.Method.Equals("DELETE") ? true : null,
                PatchStatus = item.Method.Equals("PATCH") ? true : null
            });
        }

        list = list
            .GroupBy(x => x.PermissionCode)
            .Select(x =>
            {
                var permission = x.FirstOrDefault();

                foreach (var permissionx in x)
                {
                    permission = permission with
                    {
                        PostStatus = permission.PostStatus ?? permissionx.PostStatus,
                        GetStatus = permission.GetStatus ?? permissionx.GetStatus,
                        PutStatus = permission.PutStatus ?? permissionx.PutStatus,
                        DeleteStatus = permission.DeleteStatus ?? permissionx.DeleteStatus,
                        PatchStatus = permission.PatchStatus ?? permissionx.PatchStatus
                    };
                }

                return permission;
            })
            .ToList();

        var success = await _userAuthorizationService.CreatePermissionsAsync(Id, list, cancellationToken);

        if (!success)
            throw new BadRequestException("Cant add permission");

        return Unit.Value;
    }
    
    /// <summary>
    /// Add Permissions Group
    /// </summary>
    /// <param name="ApplicationId"></param>
    /// <param name="ServiceId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("group/{ApplicationId}")]
    [Produces(Constants.HeaderJson)]
    [SwaggerResponse(HttpStatusCode.OK, typeof(Unit), Description = "Successfully to Add Permissions")]
    [SwaggerResponse(HttpStatusCode.BadRequest, typeof(Unit), Description = Constants.ApiErrorDescription.BadRequest)]
    [SwaggerResponse(HttpStatusCode.Unauthorized, typeof(Unit), Description = Constants.ApiErrorDescription.Unauthorized)]
    [SwaggerResponse(HttpStatusCode.Forbidden, typeof(Unit), Description = Constants.ApiErrorDescription.Forbidden)]
    [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(Unit), Description = Constants.ApiErrorDescription.InternalServerError)]
    public async Task<Unit> AddGroup([BindRequired] Guid ApplicationId,[FromQuery][BindRequired] Guid ServiceId, CancellationToken cancellationToken)
    {
        var controllerActionList = Assembly.GetAssembly(typeof(Startup)).GetTypes()
            .Where(type => typeof(ControllerBase).IsAssignableFrom(type) &&
                type.GetCustomAttributes<ServiceFilterAttribute>().Any(x => x.ServiceType.Equals(typeof(ApiAuthorizeFilterAttribute))) &&
                !type.GetCustomAttributes<ServiceFilterAttribute>().Any(x => x.ServiceType.Equals(typeof(ApiDevelopmentFilterAttribute))))
            .SelectMany(type => type
                .GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public)
                .Where(x => !x.GetCustomAttributes<CompilerGeneratedAttribute>().Any() &&
                    x.GetCustomAttributes<SwaggerResponseAttribute>().Any())
                .Select(x =>
                {
                    var method = string.Empty;
                    var urlExt = string.Empty;
                    List<string> group = new List<string>();

                    if (x.GetCustomAttribute<HttpGetAttribute>() is var httpAttr && httpAttr != null)
                    {
                        method = "GET";
                        urlExt = httpAttr.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPostAttribute>() is var httpAttr1 && httpAttr1 != null)
                    {
                        method = "POST";
                        urlExt = httpAttr1.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPutAttribute>() is var httpAttr2 && httpAttr2 != null)
                    {
                        method = "PUT";
                        urlExt = httpAttr2.Template;
                    }
                    else if (x.GetCustomAttribute<HttpDeleteAttribute>() is var httpAttr3 && httpAttr3 != null)
                    {
                        method = "DELETE";
                        urlExt = httpAttr3.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPatchAttribute>() is var httpAttr4 && httpAttr4 != null)
                    {
                        method = "PATCH";
                        urlExt = httpAttr4.Template;
                    }
                    
                    if (x.GetCustomAttribute<ApiUserGroupCustomAttribute>() is var groupAttr && groupAttr != null)
                    {
                        group = groupAttr.Group.ToList();
                    }

                    urlExt = string.IsNullOrEmpty(urlExt) ? string.Empty : $"/{urlExt}";

                    return new
                    {
                        Controller = type.Name.Replace("Controller", string.Empty).ToLower(),
                        Action = x.Name.ToLower(),
                        Method = method,
                        Group = group
                    };
                }))
            .OrderBy(x => x.Controller)
            .ThenBy(x => x.Action)
            .ToList();

        var permissionLists = await _userAuthorizationService.GetPermissionListAsync(applicationId: ApplicationId, cancellationToken);
        
        var groupList = await _userAuthorizationService.GetPermissionGroupListAsync(applicationId: ApplicationId, cancellationToken);


        var listGroups = controllerActionList.SelectMany(x => x.Group).GroupBy(x => x).Select(x => x.Key).OrderBy(x => x).ToList();
        
        foreach (var item in listGroups)
        {
            var guidList = new List<Guid>();
            var group = controllerActionList.Where(x => x.Group.Contains(item)).ToList();
            foreach (var var in group)
            {
                var permissionId = permissionLists.Where(x =>
                    x.PermissionCode == $"{var.Controller}_{var.Action}" && 
                    x.RequestType.ToLower().Equals(var.Method.ToLower()) &&
                    x.Service.ServiceId.Equals(ServiceId)).Select(x => x.PermissionId).ToList();
                
                guidList.AddRange(permissionId);
            }

            var checkExist = groupList.Data.Select(x => x.GroupCode).Any(x => x.ToLower().Equals(item.ToLower()));

            var idGroup = checkExist
                ? groupList.Data.Where(x => x.GroupCode.ToLower().Contains(item.ToLower())).Select(x => x.GroupId)
                    .FirstOrDefault()
                : null;

            var success = await _userAuthorizationService.CreateGroupPermissionsAsync(checkExist, ApplicationId, item, idGroup, guidList, cancellationToken);
            
            if (!success)
               throw new BadRequestException("Cant add Group permission");
        }
        
        return Unit.Value;
    }
}