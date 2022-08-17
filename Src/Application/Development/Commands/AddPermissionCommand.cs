using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using JsonApiSerializer.JsonApi;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Dtos;

namespace MsCbm.Application.Development.Commands;

/// <summary>
/// AddPermissionCommand
/// </summary>
public class AddPermissionCommand : IRequest<DocumentRootJson<ResponsePermissionVm>>
{
    /// <summary>
    /// Gets or sets ServiceId
    /// </summary>
    [BindRequired]
    public Guid ServiceId { get; set; }

    /// <summary>
    /// Gets or sets ApplicationId
    /// </summary>
    [BindRequired]
    public Guid ApplicationId { get; set; }

    /// <summary>
    /// Gets or sets ControllerList
    /// </summary>
    [BindRequired]
    public List<ControllerListDto> ControllerList { get; set; }

    /// <summary>
    /// Handling CreateActivityMasterCommand
    /// </summary>
    public class AddPermissionCommandHandler : IRequestHandler<AddPermissionCommand, DocumentRootJson<ResponsePermissionVm>>
    {
        private readonly IUserAuthorizationService _userAuthorizationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddPermissionCommandHandler"/> class.
        /// </summary>
        /// <param name="userAuthorizationService">Set userAuthorizationService to get User's Attributes</param>
        public AddPermissionCommandHandler(IUserAuthorizationService userAuthorizationService)
        {
            _userAuthorizationService = userAuthorizationService;
        }

        /// <summary>
        /// Handle
        /// </summary>
        /// <param name="request">
        /// The encapsulated request body
        /// </param>
        /// <param name="cancellationToken">
        /// The cancellation token to perform cancel the operation
        /// </param>
        /// <returns>Add permission to UMS</returns>
        public async Task<DocumentRootJson<ResponsePermissionVm>> Handle(AddPermissionCommand request, CancellationToken cancellationToken)
        {
            var list = new List<PermissionDto>();
            foreach (var item in request.ControllerList)
            {
                list.Add(new PermissionDto
                {
                    ServiceId = request.ServiceId,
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

            var response =
                await _userAuthorizationService.CreatePermissionsAsync(request.ApplicationId, list, cancellationToken);

            var result = new ResponsePermissionVm { ResponsePermissionDtos = response };

            return JsonApiExtensions.ToJsonApi(result);
        }
    }
}