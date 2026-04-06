// -----------------------------------------------------------------------------------
// Filename: Create.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using FluentValidation;
using NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;
using NetCa.Web.Mappers;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Categories;

/// <summary>
/// Request model for creating a category.
/// </summary>
public sealed record CreateCategoryRequest(string Name, string? Description)
{
    /// <summary>
    /// Gets or sets apiVersion
    /// </summary>
    [QueryParam]
    [BindFrom("api-version")]
    public string? ApiVersion { get; set; }
}

/// <summary>
/// Endpoint to create a new category.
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
public sealed class Create(
    CategoryResourceMapper mapper,
    IValidator<CreateCategoryCommand> validator)
    : Endpoint<CreateCategoryRequest, JsonApiDocument<JsonApiResource<CategoryAttributes>>>
{
    /// <summary>
    /// Configures the endpoint.
    /// </summary>
    public override void Configure()
    {
        Post("");
        Group<CategoriesGroup>();
        Description(b => b
            .ProducesProblemDetails(contentType: JsonApiMapper.ContentType));
        Summary(s =>
        {
            s.Summary = "Create a new category";
            s.Description = "Creates a category and returns the created resource document. " +
                            "Requires RoleLevel: SuperAdmin, BasisAdmin. " +
                            "RoleGroup: ManageAdmin, ManageCatalog.";
            s.Responses[201] = "Category created";
            s.Responses[400] = "Bad request or unsupported API version";
            s.Responses[403] = "Forbidden";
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
    public override async Task HandleAsync(CreateCategoryRequest req, CancellationToken ct)
    {
        var command = new CreateCategoryCommand(req.Name, req.Description) { ApiVersion = req.ApiVersion };

        var validationResult = await validator.ValidateAsync(command, ct).ConfigureAwait(false);
        if (!validationResult.IsValid)
        {
            ValidationFailures.AddRange(validationResult.Errors);
            ThrowIfAnyErrors();
            return;
        }

        var result = await command.ExecuteAsync(ct).ConfigureAwait(false);

        var document = new JsonApiDocument<JsonApiResource<CategoryAttributes>>(mapper.ToResource(result))
        {
            Links = JsonApiMapper.CreateSelfLink(HttpContext.Request)
        };

        HttpContext.Response.Headers.Location = $"/api/categories/{result.Id}";
        await Send.ResultAsync(JsonApiMapper.Created(document)).ConfigureAwait(false);
    }
}
