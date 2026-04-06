// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Products.RestoreProduct;

/// <summary>
/// Command to restore a Product from soft delete.
/// </summary>
public sealed record RestoreProductCommand(Guid Id) : ICommand<bool>;
