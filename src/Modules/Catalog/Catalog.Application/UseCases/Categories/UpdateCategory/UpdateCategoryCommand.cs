// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.UpdateCategory;

/// <summary>
/// Command to update a Category.
/// </summary>
public sealed record UpdateCategoryCommand(
    Guid Id,
    string Name,
    string? Description) : ICommand<CategoryDto>;
