// -----------------------------------------------------------------------------------
// Filename: Delete.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// --------------------------   ---------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Products.DeleteProduct;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Products;

/// <summary>
/// Request to delete a Product.
/// </summary>
/// <param name="Id">Product identifier.</param>
public sealed record DeleteProductRequest(Guid Id);

/// <summary>
/// Endpoint to soft delete a Product.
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
public sealed class Delete : Endpoint<DeleteProductRequest>
{
    /// <summary>
    /// Configures route, group, and Swagger summary.
    /// </summary>
    public override void Configure()
    {
        Delete("/{id}");
        Group<ProductsGroup>();
        Description(
            b => b
            .Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(404, JsonApiMapper.ContentType));
        Summary(s =>
        {
            s.Summary = "Delete a product";
            s.Description = "Soft deletes a product. " +
                            "Requires RoleLevel: SuperAdmin, BasisAdmin. " +
                            "RoleGroup: ManageAdmin, ManageCatalog.";
            s.Responses[204] = "Product deleted";
            s.Responses[400] = "Bad request or unsupported API version";
            s.Responses[404] = "Product not found";
        });

        var rateLimiting = Resolve<AppSetting>().RateLimiting;
        if (rateLimiting.IsEnabled)
        {
            Throttle(rateLimiting.DeleteHitLimit, rateLimiting.DurationSeconds);
        }
    }

    /// <summary>
    /// Handles product deletion.
    /// Versioning is enforced globally via middleware using query parameters.
    /// </summary>
    /// <param name="req">The delete product request.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public override async Task HandleAsync(DeleteProductRequest req, CancellationToken ct)
    {
        var currentUser = Resolve<ICurrentUser>();
        var cmd = new DeleteProductCommand(req.Id, currentUser.UserName);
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
