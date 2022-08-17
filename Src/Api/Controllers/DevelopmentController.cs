// ------------------------------------------------------------------------------------
// DevelopmentController.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using JsonApiSerializer.JsonApi;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using MsCbm.Api.Extension;
using MsCbm.Api.Filters;
using MsCbm.Application.Common.Models;
using MsCbm.Application.Development.Commands;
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
    /// <summary>
    /// Initializes a new instance of the <see cref="DevelopmentController"/> class.
    /// </summary>
    /// <param name="logger">Set logger to perform logging</param>
    /// <returns></returns>
    public DevelopmentController(ILogger<DevelopmentController> logger)
        : base(logger)
    {
    }

    /// <summary>
    /// Add Permissions
    /// </summary>
    /// <param name="applicationId"></param>
    /// <param name="serviceId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("permissions/{applicationId}")]
    [Produces(Constants.HeaderJson)]
    [SwaggerResponse(HttpStatusCode.OK, typeof(Unit), Description = "Successfully to Add Permissions")]
    [SwaggerResponse(HttpStatusCode.BadRequest, typeof(Unit), Description = Constants.ApiErrorDescription.BadRequest)]
    [SwaggerResponse(HttpStatusCode.Unauthorized, typeof(Unit), Description = Constants.ApiErrorDescription.Unauthorized)]
    [SwaggerResponse(HttpStatusCode.Forbidden, typeof(Unit), Description = Constants.ApiErrorDescription.Forbidden)]
    [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(Unit), Description = Constants.ApiErrorDescription.InternalServerError)]
    public async Task<DocumentRootJson<ResponsePermissionVm>> AddPermissions([BindRequired] Guid applicationId, [FromQuery] [BindRequired] Guid serviceId, CancellationToken cancellationToken)
    {
        var controllerActionList = GetControllerListExtension.GetControllerList();
        
        var command = new AddPermissionCommand
        {
            ApplicationId = applicationId,
            ServiceId = serviceId,
            ControllerList = controllerActionList
        };

        return await Mediator.Send(command, cancellationToken);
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
    public async Task<DocumentRootJson<ResponsePermissionGroupVM>> AddGroup([BindRequired] Guid applicationId, [FromQuery] [BindRequired] Guid serviceId, CancellationToken cancellationToken)
    {
        var controllerActionList = GetControllerListExtension.GetControllerList();
        
        var command = new AddPermissionGroupCommand
        {
            ApplicationId = applicationId,
            ServiceId = serviceId,
            ControllerList = controllerActionList
        };

        return await Mediator.Send(command, cancellationToken);
    }
    
    /// <summary>
    /// Add Permissions Role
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
        
        var command = new AddPermissionGroupCommand
        {
            ApplicationId = applicationId,
            ControllerList = controllerActionList
        };

        return await Mediator.Send(command, cancellationToken);   
    }
}