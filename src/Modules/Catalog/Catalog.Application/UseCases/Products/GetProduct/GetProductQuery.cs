// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Products.GetProduct;

/// <summary>
/// Query to retrieve a single Product.
/// </summary>
public sealed record GetProductQuery(Guid Id) : ICommand<ProductDto?>;
