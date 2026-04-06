// -----------------------------------------------------------------------------------
// Filename: Update.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.UpdateCategory;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Categories;

/// <summary>
/// Endpoint to update an existing category.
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
public sealed class Update(CategoryResourceMapper mapper) : Endpoint<UpdateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>
{
    /// <summary>
    /// Configures the endpoint.
    /// </summary>
    public override void Configure()
    {
        Put("/{id}");
        Group<CategoriesGroup>();
        Description(
            b => b
            .Produces<JsonApiDocument<JsonApiResource<CategoryAttributes>>>(contentType: JsonApiMapper.ContentType).Produces<JsonApiErrorsDocument>(400, JsonApiMapper.ContentType)
            .Produces<JsonApiErrorsDocument>(404, JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "Update a category";
            s.Description = "Updates a category and returns the updated resource document. " +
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
    /// <param name="req"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public override async Task HandleAsync(UpdateCategoryCommand req, CancellationToken ct)
    {
        var result = await req.ExecuteAsync(ct).ConfigureAwait(false);

        var document = new JsonApiDocument<JsonApiResource<CategoryAttributes>>(mapper.ToResource(result))
        {
            Links = JsonApiMapper.CreateSelfLink(HttpContext.Request)
        };

        await Send.ResultAsync(JsonApiMapper.Ok(document)).ConfigureAwait(false);
    }
}
