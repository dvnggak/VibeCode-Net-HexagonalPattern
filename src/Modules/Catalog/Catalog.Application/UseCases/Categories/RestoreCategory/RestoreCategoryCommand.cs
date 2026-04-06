// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.RestoreCategory;

/// <summary>
/// Command to restore a Category from soft delete.
/// </summary>
public sealed record RestoreCategoryCommand(Guid Id) : ICommand<bool>;
