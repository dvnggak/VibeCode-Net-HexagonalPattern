// -----------------------------------------------------------------------------------
// Filename: Gets.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Products.GetProducts;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Products;

/// <summary>
/// Endpoint to list Products with pagination.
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
public sealed class Gets(ProductResourceMapper mapper) : Endpoint<GetProductsQuery, JsonApiDocument<IEnumerable<JsonApiResource<ProductAttributes>>>>
{
    /// <summary>
    /// Configures route, group, and Swagger summary.
    /// </summary>
    public override void Configure()
    {
        Get("");
        Group<ProductsGroup>();
        Description(
            b => b
            .Produces<JsonApiDocument<List<JsonApiResource<ProductAttributes>>>>(contentType: JsonApiMapper.ContentType).Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "List products";
            s.Description = "Returns a paged list of product resource documents. " +
                            "Requires RoleLevel: SuperAdmin, BasisAdmin, ApplicationAdmin. " +
                            "RoleGroup: ManageAdmin, ManageCatalog.";
            s.Responses[200] = "Successful response";
            s.Responses[400] = "Bad request or unsupported API version";
        });
    }

    /// <summary>
    /// Handles product listing.
    /// Versioning is enforced globally via middleware using query parameters.
    /// </summary>
    /// <param name="req">The get products query.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public override async Task HandleAsync(GetProductsQuery req, CancellationToken ct)
    {
        var result = await req.ExecuteAsync(ct).ConfigureAwait(false);

        var document = new JsonApiDocument<List<JsonApiResource<ProductAttributes>>>(
            result.Items.Select(mapper.ToResource).ToList())
        {
            Meta = new JsonApiPaginationMeta(result.TotalCount, result.PageNumber, result.PageSize),
            Links = JsonApiMapper.CreatePagedLinks(HttpContext.Request, result)
        };

        await Send.ResultAsync(JsonApiMapper.Ok(document)).ConfigureAwait(false);
    }
}
