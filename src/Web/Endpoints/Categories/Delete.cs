// -----------------------------------------------------------------------------------
// Filename: Delete.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.DeleteCategory;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Categories;

/// <summary>
/// Request model for deleting a category.
/// </summary>
/// <param name="Id">Category id.</param>
public sealed record DeleteCategoryRequest(Guid Id);

/// <summary>
/// Endpoint to delete a category.
/// </summary>
[ApiAuthorizeRoleLevel(
Level = [
    NetCaConstants.RoleLevel.SuperAdmin,
    NetCaConstants.RoleLevel.BasisAdmin,
    NetCaConstants.RoleLevel.ApplicationAdmin,
    NetCaConstants.RoleLevel.CustomerAdmin
]
)]
[ApiAuthorizeGroup(
Group = [
    NetCaConstants.Group.ManageAdmin,
    NetCaConstants.Group.ManageCustomerAdmin,
    NetCaConstants.Group.ManageApplicationAdmin,
    NetCaConstants.Group.ManageRoleLevel
]
)]
public sealed class Delete : Endpoint<DeleteCategoryRequest>
{
    /// <summary>
    /// Configures the endpoint.
    /// </summary>
    public override void Configure()
    {
        Delete("/{id}");
        Group<CategoriesGroup>();
        var rateLimiting = Resolve<AppSetting>().RateLimiting;
        if (rateLimiting.IsEnabled)
        {
            Throttle(rateLimiting.DeleteHitLimit, rateLimiting.DurationSeconds);
        }
    }

    /// <summary>
    /// Executes the endpoint.
    /// </summary>
    /// <param name="req"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public override async Task HandleAsync(DeleteCategoryRequest req, CancellationToken ct)
    {
        var currentUser = Resolve<ICurrentUser>();
        var cmd = new DeleteCategoryCommand(req.Id, currentUser.UserName);
        var result = await cmd.ExecuteAsync(ct).ConfigureAwait(false);

        if (!result)
        {
            var result404 = Results.Json(
                JsonApiMapper.NotFound(),
                contentType: JsonApiMapper.ContentType,
                statusCode: StatusCodes.Status404NotFound);
            await Send.ResultAsync(result404).ConfigureAwait(false);
            return;
        }

        await Send.ResultAsync(Results.NoContent()).ConfigureAwait(false);
    }
}
