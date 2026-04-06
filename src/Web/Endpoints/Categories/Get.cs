// -----------------------------------------------------------------------------------
// Filename: Get.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategory;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Categories;

/// <summary>
/// Endpoint to retrieve a category by ID.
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
public sealed class Get(CategoryResourceMapper mapper) : Endpoint<GetCategoryQuery, JsonApiDocument<JsonApiResource<CategoryAttributes>>>
{
    /// <summary>
    /// Configures the endpoint.
    /// </summary>
    public override void Configure()
    {
        Get("/{id}");
        Group<CategoriesGroup>();
        Description(
            b => b
            .Produces<JsonApiDocument<JsonApiResource<CategoryAttributes>>>(contentType: JsonApiMapper.ContentType).Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(404, JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "Get a category";
            s.Description = "Retrieves a category by ID. " +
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
    public override async Task HandleAsync(GetCategoryQuery req, CancellationToken ct)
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

        var document = new JsonApiDocument<JsonApiResource<CategoryAttributes>>(mapper.ToResource(result));

        await Send.ResultAsync(JsonApiMapper.Ok(document)).ConfigureAwait(false);
    }
}
