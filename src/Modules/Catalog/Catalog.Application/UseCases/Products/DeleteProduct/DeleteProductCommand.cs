// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Products.DeleteProduct;

/// <summary>
/// Command to soft delete a Product.
/// </summary>
public sealed record DeleteProductCommand(Guid Id, string? DeletedBy) : ICommand<bool>;
