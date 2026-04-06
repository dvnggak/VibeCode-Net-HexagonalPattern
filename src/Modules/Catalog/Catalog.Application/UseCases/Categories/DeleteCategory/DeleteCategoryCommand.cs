// -----------------------------------------------------------------------------------
// Filename: DeleteCategoryCommand.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.DeleteCategory;

/// <summary>
/// Command to soft delete a Category.
/// </summary>
public sealed record DeleteCategoryCommand(Guid Id, string? DeletedBy) : ICommand<bool>;
