// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Products.PatchProduct;

/// <summary>
/// Command to partially update a Product.
/// </summary>
/// <param name="Id">The product identifier.</param>
/// <param name="Name">Optional new name for the product.</param>
/// <param name="Description">Optional new description for the product.</param>
/// <param name="Price">Optional new price for the product.</param>
/// <param name="CategoryId">Optional new category identifier for the product.</param>
/// <param name="IsActive">Optional new active status for the product.</param>
public sealed record PatchProductCommand(
    Guid Id,
    string? Name = null,
    string? Description = null,
    decimal? Price = null,
    Guid? CategoryId = null,
    bool? IsActive = null) : ICommand<ProductDto>;
