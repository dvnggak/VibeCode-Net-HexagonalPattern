// -----------------------------------------------------------------------------------
// Filename: GetCategoryQuery.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategory;

/// <summary>
/// Query to retrieve a single Category.
/// </summary>
public sealed record GetCategoryQuery(Guid Id) : ICommand<CategoryDto?>;
