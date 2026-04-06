// -----------------------------------------------------------------------------------
// Filename: Get.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Products.GetProduct;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Products;

/// <summary>
/// Endpoint to retrieve a Product by its identifier.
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
public sealed class Get(ProductResourceMapper mapper) : Endpoint<GetProductQuery, JsonApiDocument<JsonApiResource<ProductAttributes>>>
{
    /// <summary>
    /// Configures route, group, and Swagger summary.
    /// </summary>
    public override void Configure()
    {
        Get("/{id}");
        Group<ProductsGroup>();
        Description(
            b => b
            .Produces<JsonApiDocument<JsonApiResource<ProductAttributes>>>(contentType: JsonApiMapper.ContentType).Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(404, JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "Get a product";
            s.Description = "Retrieves a product by ID. " +
                            "Requires RoleLevel: SuperAdmin, BasisAdmin, ApplicationAdmin. " +
                            "RoleGroup: ManageAdmin, ManageCatalog.";
            s.Responses[200] = "Product found";
            s.Responses[400] = "Bad request or unsupported API version";
            s.Responses[404] = "Product not found";
        });

        var rateLimiting = Resolve<AppSetting>().RateLimiting;
        if (rateLimiting.IsEnabled)
        {
            Throttle(rateLimiting.ReadHitLimit, rateLimiting.DurationSeconds);
        }
    }

    /// <summary>
    /// Handles product retrieval.
    /// Versioning is enforced globally via middleware using query parameters.
    /// </summary>
    /// <param name="req">The get product query.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public override async Task HandleAsync(GetProductQuery req, CancellationToken ct)
    {
        var result = await req.ExecuteAsync(ct).ConfigureAwait(false);

        if (result is null)
        {
            var result404 = Results.Json(
                JsonApiMapper.NotFound(),
                contentType: JsonApiMapper.ContentType,
                statusCode: StatusCodes.Status404NotFound);
            await Send.ResultAsync(result404).ConfigureAwait(false);
            return;
        }

        var document = new JsonApiDocument<JsonApiResource<ProductAttributes>>(mapper.ToResource(result));
        await Send.ResultAsync(JsonApiMapper.Ok(document)).ConfigureAwait(false);
    }
}
