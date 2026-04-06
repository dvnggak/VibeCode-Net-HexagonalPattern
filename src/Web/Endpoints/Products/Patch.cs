// -----------------------------------------------------------------------------------
// Filename: Patch.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Products.PatchProduct;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Products;

/// <summary>
/// Endpoint to partially update a product.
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
public sealed class Patch(ProductResourceMapper mapper) : Endpoint<PatchProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>
{
    /// <summary>
    /// Configures the endpoint.
    /// </summary>
    public override void Configure()
    {
        Patch("/{id}");
        Group<ProductsGroup>();
        Description(
            b => b
            .Produces<JsonApiDocument<JsonApiResource<ProductAttributes>>>(contentType: JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(404, JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "Patch a product";
            s.Description = "Partially updates a product. " +
                            "Requires RoleLevel: SuperAdmin, BasisAdmin. " +
                            "RoleGroup: ManageAdmin, ManageCatalog.";
        });

        var rateLimiting = Resolve<AppSetting>().RateLimiting;
        if (rateLimiting.IsEnabled)
        {
            Throttle(rateLimiting.WriteHitLimit, rateLimiting.DurationSeconds);
        }
    }

    /// <summary>
    /// Executes the endpoint.
    /// </summary>
    /// <param name="req">The patch request.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The updated product.</returns>
    public override async Task HandleAsync(PatchProductCommand req, CancellationToken ct)
    {
        var result = await req.ExecuteAsync(ct).ConfigureAwait(false);

        var document = new JsonApiDocument<JsonApiResource<ProductAttributes>>(mapper.ToResource(result))
        {
            Links = JsonApiMapper.CreateSelfLink(HttpContext.Request)
        };

        await Send.ResultAsync(JsonApiMapper.Ok(document)).ConfigureAwait(false);
    }
}
