// -----------------------------------------------------------------------------------
// Filename: Update.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Products.UpdateProduct;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Products;

/// <summary>
/// Endpoint to update a Product.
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
public sealed class Update(ProductResourceMapper mapper) : Endpoint<UpdateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>
{
    /// <summary>
    /// Configures route, group, and Swagger summary.
    /// </summary>
    public override void Configure()
    {
        Put("/{id}");
        Group<ProductsGroup>();
        Description(
            b => b
            .Accepts<UpdateProductCommand>("application/json")
            .Produces<JsonApiDocument<JsonApiResource<ProductAttributes>>>(contentType: JsonApiMapper.ContentType).Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(404, JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "Update a product";
            s.Description = "Updates a product and returns the updated resource document. " +
                            "Requires RoleLevel: SuperAdmin, BasisAdmin. " +
                            "RoleGroup: ManageAdmin, ManageCatalog.";
            s.Responses[200] = "Successful response";
            s.Responses[400] = "Bad request or unsupported API version";
            s.Responses[404] = "Product not found";
        });

        var rateLimiting = Resolve<AppSetting>().RateLimiting;
        if (rateLimiting.IsEnabled)
        {
            Throttle(rateLimiting.WriteHitLimit, rateLimiting.DurationSeconds);
        }
    }

    /// <summary>
    /// Handles product update.
    /// Versioning is enforced globally via middleware using query parameters.
    /// </summary>
    /// <param name="req">The update product command.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public override async Task HandleAsync(UpdateProductCommand req, CancellationToken ct)
    {
        var result = await req.ExecuteAsync(ct).ConfigureAwait(false);

        var document = new JsonApiDocument<JsonApiResource<ProductAttributes>>(mapper.ToResource(result))
        {
            Links = JsonApiMapper.CreateSelfLink(HttpContext.Request)
        };

        await Send.ResultAsync(JsonApiMapper.Ok(document)).ConfigureAwait(false);
    }
}
