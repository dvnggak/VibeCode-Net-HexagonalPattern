// -----------------------------------------------------------------------------------
// Filename: Gets.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategories;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Categories;

/// <summary>
/// Endpoint to list categories with pagination.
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
public sealed class Gets(CategoryResourceMapper mapper) : Endpoint<GetCategoriesQuery, JsonApiDocument<List<JsonApiResource<CategoryAttributes>>>>
{
    /// <summary>
    /// Configures the endpoint.
    /// </summary>
    public override void Configure()
    {
        Get("");
        Group<CategoriesGroup>();
        Description(
            b => b
            .Produces<JsonApiDocument<List<JsonApiResource<CategoryAttributes>>>>(contentType: JsonApiMapper.ContentType).Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "List categories";
            s.Description = "Returns a paginated list. " +
                            "Requires RoleLevel: SuperAdmin, BasisAdmin, ApplicationAdmin. " +
                            "RoleGroup: ManageAdmin, ManageCatalog.";
        });

        var rateLimiting = Resolve<AppSetting>().RateLimiting;
        if (rateLimiting.IsEnabled)
        {
            Throttle(rateLimiting.ReadHitLimit, rateLimiting.DurationSeconds);
        }
    }

    /// <summary>
    /// Executes the endpoint.
    /// </summary>
    /// <param name="req"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public override async Task HandleAsync(GetCategoriesQuery req, CancellationToken ct)
    {
        var result = await req.ExecuteAsync(ct).ConfigureAwait(false);

        var document = new JsonApiDocument<List<JsonApiResource<CategoryAttributes>>>(
            result.Items.Select(mapper.ToResource).ToList())
        {
            Meta = new JsonApiPaginationMeta(result.TotalCount, result.PageNumber, result.PageSize),
            Links = JsonApiMapper.CreatePagedLinks(HttpContext.Request, result)
        };

        await Send.ResultAsync(JsonApiMapper.Ok(document)).ConfigureAwait(false);
    }
}
