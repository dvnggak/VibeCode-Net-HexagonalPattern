// -----------------------------------------------------------------------------------
// Filename: PatchCategoryCommand.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.PatchCategory;

/// <summary>
/// Command to partially update a Category.
/// </summary>
/// <param name="Id">The category identifier.</param>
/// <param name="Name">Optional new name for the category.</param>
/// <param name="Description">Optional new description for the category.</param>
/// <param name="IsActive">Optional new active status for the category.</param>
public sealed record PatchCategoryCommand(
    Guid Id,
    string? Name = null,
    string? Description = null,
    bool? IsActive = null) : ICommand<CategoryDto>;
