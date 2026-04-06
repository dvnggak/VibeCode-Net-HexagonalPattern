// -----------------------------------------------------------------------------------
// Filename: Create.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Products.CreateProduct;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Products;

/// <summary>
/// Endpoint to create a new Product.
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
public sealed class Create(ProductResourceMapper mapper) : Endpoint<CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>
{
    /// <summary>
    /// Configures route, group, and Swagger summary.
    /// </summary>
    public override void Configure()
    {
        Post("");
        Group<ProductsGroup>();
        Description(
            b => b
            .Accepts<CreateProductCommand>("application/json")
            .Produces<JsonApiDocument<JsonApiResource<ProductAttributes>>>(201, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(401, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(403, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(500, JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "Create a new product";
            s.Description = "Creates a product and returns the created resource document. " +
                            "Requires RoleLevel: SuperAdmin, BasisAdmin. " +
                            "RoleGroup: ManageAdmin, ManageCatalog.";
            s.Responses[201] = "Product created";
            s.Responses[400] = "Bad request or unsupported API version";
            s.Responses[401] = "Unauthorized";
            s.Responses[403] = "Forbidden";
            s.Responses[500] = "Internal server error";
        });

        var rateLimiting = Resolve<AppSetting>().RateLimiting;
        if (rateLimiting.IsEnabled)
        {
            Throttle(rateLimiting.WriteHitLimit, rateLimiting.DurationSeconds);
        }
    }

    /// <summary>
    /// Handles product creation.
    /// Versioning is enforced globally via middleware using query parameters.
    /// </summary>
    /// <param name="req">The create product command.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public override async Task HandleAsync(CreateProductCommand req, CancellationToken ct)
    {
        var result = await req.ExecuteAsync(ct).ConfigureAwait(false);

        var document = new JsonApiDocument<JsonApiResource<ProductAttributes>>(mapper.ToResource(result))
        {
            Links = JsonApiMapper.CreateSelfLink(HttpContext.Request)
        };

        HttpContext.Response.Headers.Location = $"/api/products/{result.Id}";
        await Send.ResultAsync(JsonApiMapper.Created(document)).ConfigureAwait(false);
    }
}
