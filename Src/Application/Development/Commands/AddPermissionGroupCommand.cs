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
/// AddPermissionGroupCommand
/// </summary>
public class AddPermissionGroupCommand : IRequest<DocumentRootJson<ResponsePermissionGroupVM>>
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
    public class AddPermissionGroupCommandHandler : IRequestHandler<AddPermissionGroupCommand, DocumentRootJson<ResponsePermissionGroupVM>>
    {
        private readonly IUserAuthorizationService _userAuthorizationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddPermissionGroupCommandHandler"/> class.
        /// </summary>
        /// <param name="userAuthorizationService">Set userAuthorizationService to get User's Attributes</param>
        public AddPermissionGroupCommandHandler(IUserAuthorizationService userAuthorizationService)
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
        /// <returns>Add permission Group to UMS</returns>
        public async Task<DocumentRootJson<ResponsePermissionGroupVM>> Handle(AddPermissionGroupCommand request, CancellationToken cancellationToken)
        {
            var permissionLists = await _userAuthorizationService.GetPermissionListAsync(request.ApplicationId, cancellationToken);
            var groupList =
                await _userAuthorizationService.GetPermissionGroupListAsync(request.ApplicationId, cancellationToken);
            List<ResponsePermissionGroup> responsePermissionGroups = new List<ResponsePermissionGroup>();
            var listGroups = request.ControllerList.SelectMany(x => x.Group).GroupBy(x => x).Select(x => x.Key)
                .OrderBy(x => x).ToList();

            foreach (var item in listGroups)
            {
                var guidList = new List<Guid>();
                var group = request.ControllerList.Where(x => x.Group.Contains(item)).ToList();
                foreach (var var in group)
                {
                    var permissionId = permissionLists.Where(x =>
                        x.PermissionCode == $"{var.Controller}_{var.Action}" &&
                        x.RequestType.ToLower().Equals(var.Method.ToLower()) &&
                        x.Service.ServiceId.Equals(request.ServiceId)).Select(x => x.PermissionId).ToList();

                    guidList.AddRange(permissionId);
                }

                var checkExist = groupList.Select(x => x.GroupCode).Any(x => x.ToLower().Equals(item.ToLower()));

                var idGroup = checkExist
                    ? groupList.Where(x => x.GroupCode.ToLower().Contains(item.ToLower())).Select(x => x.GroupId)
                        .FirstOrDefault()
                    : null;

                var controllerList = group.Select(x => x.Action).ToList();
                var response = await _userAuthorizationService.CreateGroupPermissionsAsync(
                    checkExist, request.ApplicationId, item, idGroup, guidList, cancellationToken);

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
    }
}