// ------------------------------------------------------------------------------------
// DevelopmentController.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Duende.IdentityServer.Extensions;
using JsonApiSerializer.JsonApi;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using MsCbm.Api.Extension;
using MsCbm.Api.Filters;
using MsCbm.Application.Common.Exceptions;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using MsCbm.Application.Dtos;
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
    private readonly AppSetting _appSetting;

    /// <summary>
    /// Initializes a new instance of the <see cref="DevelopmentController"/> class.
    /// </summary>
    /// <param name="userAuthorizationService">Set userAuthorizationService to get User's Attributes</param>
    /// <param name="logger">Set logger to perform logging</param>
    /// <param name="appSetting"></param>
    /// <returns></returns>
    public DevelopmentController(IUserAuthorizationService userAuthorizationService, ILogger<DevelopmentController> logger, AppSetting appSetting)
        : base(logger)
    {
        _userAuthorizationService = userAuthorizationService;
        _appSetting = appSetting;
    }

    /// <summary>
    /// Add Permissions
    /// </summary>
    /// <param name="id"></param>
    /// <param name="serviceId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("permissions/{id}")]
    [Produces(Constants.HeaderJson)]
    [SwaggerResponse(HttpStatusCode.OK, typeof(Unit), Description = "Successfully to Add Permissions")]
    [SwaggerResponse(HttpStatusCode.BadRequest, typeof(Unit), Description = Constants.ApiErrorDescription.BadRequest)]
    [SwaggerResponse(HttpStatusCode.Unauthorized, typeof(Unit), Description = Constants.ApiErrorDescription.Unauthorized)]
    [SwaggerResponse(HttpStatusCode.Forbidden, typeof(Unit), Description = Constants.ApiErrorDescription.Forbidden)]
    [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(Unit), Description = Constants.ApiErrorDescription.InternalServerError)]
    public async Task<DocumentRootJson<ResponsePermissionVm>> AddPermissions(
        [BindRequired] Guid id, [FromQuery] [BindRequired] Guid serviceId, CancellationToken cancellationToken)
    {
        var controllerActionList = GetControllerListExtension.GetControllerList();

        var list = new List<PermissionDto>();
        foreach (var item in controllerActionList)
        {
            list.Add(new PermissionDto
            {
                ServiceId = serviceId,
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

        var response = await _userAuthorizationService.CreatePermissionsAsync(id, list, cancellationToken);

        var result = new ResponsePermissionVm { ResponsePermissionDtos = response };

        return JsonApiExtensions.ToJsonApi(result);
    }

    /// <summary>
    /// Add Permissions Group
    /// </summary>
    /// <param name="applicationId"></param>
    /// <param name="serviceId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("group/{applicationId}")]
    [Produces(Constants.HeaderJson)]
    [SwaggerResponse(HttpStatusCode.OK, typeof(Unit), Description = "Successfully to Add Permissions Group")]
    [SwaggerResponse(HttpStatusCode.BadRequest, typeof(Unit), Description = Constants.ApiErrorDescription.BadRequest)]
    [SwaggerResponse(HttpStatusCode.Unauthorized, typeof(Unit), Description = Constants.ApiErrorDescription.Unauthorized)]
    [SwaggerResponse(HttpStatusCode.Forbidden, typeof(Unit), Description = Constants.ApiErrorDescription.Forbidden)]
    [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(Unit), Description = Constants.ApiErrorDescription.InternalServerError)]
    public async Task<DocumentRootJson<ResponsePermissionGroupVM>> AddGroup(
        [BindRequired] Guid applicationId, [FromQuery] [BindRequired] Guid serviceId, CancellationToken cancellationToken)
    {
        var controllerActionList = GetControllerListExtension.GetControllerList();
        var permissionLists = await _userAuthorizationService.GetPermissionListAsync(applicationId: applicationId, cancellationToken);
        var groupList = await _userAuthorizationService.GetPermissionGroupListAsync(applicationId: applicationId, cancellationToken);
        List<ResponsePermissionGroup> responsePermissionGroups = new List<ResponsePermissionGroup>();
        var listGroups = controllerActionList.SelectMany(x => x.Group).GroupBy(x => x).Select(x => x.Key)
            .OrderBy(x => x).ToList();

        foreach (var item in listGroups)
        {
            var guidList = new List<Guid>();
            var group = controllerActionList.Where(x => x.Group.Contains(item)).ToList();
            foreach (var var in group)
            {
                var permissionId = permissionLists.Where(x =>
                    x.PermissionCode == $"{var.Controller}_{var.Action}" &&
                    x.RequestType.ToLower().Equals(var.Method.ToLower()) &&
                    x.Service.ServiceId.Equals(serviceId)).Select(x => x.PermissionId).ToList();

                guidList.AddRange(permissionId);
            }

            var checkExist = groupList.Select(x => x.GroupCode).Any(x => x.ToLower().Equals(item.ToLower()));

            var idGroup = checkExist
                ? groupList.Where(x => x.GroupCode.ToLower().Contains(item.ToLower())).Select(x => x.GroupId)
                    .FirstOrDefault()
                : null;

            var controllerList = group.Select(x => x.Action).ToList();
            var response = await _userAuthorizationService.CreateGroupPermissionsAsync(
                checkExist, applicationId, item, idGroup, guidList, cancellationToken);

            responsePermissionGroups.Add(new ResponsePermissionGroup
            {
                GroupName = item,
                Controllerlist = controllerList,
                ResponsePermissionDtos = response
            });
        }

        var result = new ResponsePermissionGroupVM { ResponsePermissionGroups = responsePermissionGroups };

        return JsonApiExtensions.ToJsonApi(result);
    }
    
    /// <summary>
    /// Add Permissions
    /// </summary>
    /// <param name="applicationId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("role/{applicationId}")]
    [Produces(Constants.HeaderJson)]
    [SwaggerResponse(HttpStatusCode.OK, typeof(Unit), Description = "Successfully to Add Permissions")]
    [SwaggerResponse(HttpStatusCode.BadRequest, typeof(Unit), Description = Constants.ApiErrorDescription.BadRequest)]
    [SwaggerResponse(HttpStatusCode.Unauthorized, typeof(Unit), Description = Constants.ApiErrorDescription.Unauthorized)]
    [SwaggerResponse(HttpStatusCode.Forbidden, typeof(Unit), Description = Constants.ApiErrorDescription.Forbidden)]
    [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(Unit), Description = Constants.ApiErrorDescription.InternalServerError)]
    public async Task<DocumentRootJson<ResponsePermissionGroupVM>> AddRole([BindRequired] Guid applicationId, CancellationToken cancellationToken)
    {
        var controllerActionList = GetControllerListExtension.GetControllerList();
        var roleList = _appSetting.AuthorizationServer.Role.ToList();
        var roleListUms = await _userAuthorizationService.GetPermissionRoleListAsync(applicationId: applicationId, cancellationToken);
        var groupListUms = await _userAuthorizationService.GetPermissionGroupListAsync(applicationId: applicationId, cancellationToken);
        var listGroupAppSetting = roleList
            .SelectMany(x => x.Group)
            .GroupBy(x => x)
            .Select(x => x.Key)
            .OrderBy(x => x)
            .ToList();
        listGroupAppSetting.RemoveAll(x => x.Equals("*"));
        var listGroupApp = controllerActionList
            .SelectMany(x => x.Group)
            .GroupBy(x => x)
            .Select(x => x.Key)
            .OrderBy(x => x).ToList();
        var responsePermissionGroups = new List<ResponsePermissionGroup>();
 
        foreach (var itemRole in roleList)
        {
            var checkGroup = true;
            
            if (!itemRole.Group.FirstOrDefault()!.Equals("*"))
                checkGroup = listGroupApp.All(itemRole.Group.Contains);

            if (!checkGroup)
            {
                responsePermissionGroups.Add(new ResponsePermissionGroup
                {
                    GroupName = itemRole.Name,
                    Controllerlist = itemRole.Group,
                    ResponsePermissionDtos = new ResponsePermissionGroupDto
                    {
                        request = "Failed",
                        Status = "One ore More Group is not the same in the Appsetting"
                    }
                }); 
                continue;
            }
            
            var guidList = new List<Guid>();
            
            foreach (var itemGroup in itemRole.Group)
            {
                List<Guid> groupId;
                if (itemRole.Group.First() == "*")
                {
                    groupId = groupListUms.Where(x => listGroupApp.Contains(x.GroupCode)).Select(x => x.GroupId.Value).ToList();
                }
                else
                {
                    groupId = groupListUms.Where(x => x.GroupCode.ToLower().Equals(itemGroup.ToLower()))
                        .Select(x => x.GroupId.Value).ToList();
                }

                if (groupId.IsNullOrEmpty())
                    throw new BadRequestException($"Group {itemGroup} doesn't exist");
                
                guidList.AddRange(groupId);
            }
            
            var checkExist = roleListUms.Select(x => x.RoleCode).Any(x => x.ToLower().Equals(itemRole.Name.ToLower()));

            var idGroup = checkExist
                ? roleListUms.Where(x => x.RoleCode.ToLower().Contains(itemRole.Name.ToLower())).Select(x => x.RoleId)
                    .FirstOrDefault()
                : null;
            
            var response = await _userAuthorizationService.CreateRolePermissionsAsync(checkExist, applicationId, itemRole.Name, idGroup, guidList, cancellationToken);

            responsePermissionGroups.Add(new ResponsePermissionGroup
            {
                GroupName = itemRole.Name,
                Controllerlist = itemRole.Group,
                ResponsePermissionDtos = response
            });
        }

        var result = new ResponsePermissionGroupVM { ResponsePermissionGroups = responsePermissionGroups };
        
        return JsonApiExtensions.ToJsonApi(result);    
    }
}