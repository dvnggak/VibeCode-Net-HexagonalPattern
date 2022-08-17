using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using JsonApiSerializer.JsonApi;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MsCbm.Application.Common.Exceptions;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using MsCbm.Application.Dtos;

namespace MsCbm.Application.Development.Commands;

/// <summary>
/// AddPermissionRoleCommand
/// </summary>
public class AddPermissionRoleCommand : IRequest<DocumentRootJson<ResponsePermissionGroupVM>>
{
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
    public class AddPermissionRoleCommandHandler : IRequestHandler<AddPermissionRoleCommand, DocumentRootJson<ResponsePermissionGroupVM>>
    {
        private readonly IUserAuthorizationService _userAuthorizationService;
        private readonly AppSetting _appSetting;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddPermissionRoleCommandHandler"/> class.
        /// </summary>
        /// <param name="userAuthorizationService">Set userAuthorizationService to get User's Attributes</param>
        /// <param name="appSetting"></param>
        public AddPermissionRoleCommandHandler(IUserAuthorizationService userAuthorizationService, AppSetting appSetting)
        {
            _userAuthorizationService = userAuthorizationService;
            _appSetting = appSetting;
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
        /// <returns>Add permission Group to UMS</returns>
        public async Task<DocumentRootJson<ResponsePermissionGroupVM>> Handle(AddPermissionRoleCommand request, CancellationToken cancellationToken)
        {
            var roleList = _appSetting.AuthorizationServer.Role.ToList();
            var roleListUms = await _userAuthorizationService.GetPermissionRoleListAsync(request.ApplicationId, cancellationToken);
            var groupListUms = await _userAuthorizationService.GetPermissionGroupListAsync(request.ApplicationId, cancellationToken);
            var listGroupAppSetting = roleList
                .SelectMany(x => x.Group)
                .GroupBy(x => x)
                .Select(x => x.Key)
                .OrderBy(x => x)
                .ToList();
            listGroupAppSetting.RemoveAll(x => x.Equals("*"));
            var listGroupApp = request.ControllerList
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
                        groupId = groupListUms.Where(x => listGroupApp.Contains(x.GroupCode))
                            .Select(x => x.GroupId.Value).ToList();
                    }
                    else
                    {
                        groupId = groupListUms.Where(x => x.GroupCode.ToLower().Equals(itemGroup.ToLower()))
                            .Select(x => x.GroupId.Value).ToList();
                    }

                    if (!groupId.Any() || groupId == null)
                        throw new BadRequestException($"Group {itemGroup} doesn't exist");

                    guidList.AddRange(groupId);
                }

                var checkExist = roleListUms.Select(x => x.RoleCode)
                    .Any(x => x.ToLower().Equals(itemRole.Name.ToLower()));

                var idGroup = checkExist
                    ? roleListUms.Where(x => x.RoleCode.ToLower().Contains(itemRole.Name.ToLower()))
                        .Select(x => x.RoleId)
                        .FirstOrDefault()
                    : null;

                var response = await _userAuthorizationService.CreateRolePermissionsAsync(checkExist, request.ApplicationId, itemRole.Name, idGroup, guidList, cancellationToken);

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
}