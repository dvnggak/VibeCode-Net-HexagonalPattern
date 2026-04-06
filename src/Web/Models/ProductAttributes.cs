// -----------------------------------------------------------------------------------
// Filename: ProductAttributes.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Web.Models;

/// <summary>
/// Product resource attributes.
/// </summary>
/// <param name="Name">Product name.</param>
/// <param name="Description">Product description.</param>
/// <param name="Price">Product price.</param>
/// <param name="CategoryId">Category id.</param>
/// <param name="IsActive">Whether product is active.</param>
/// <param name="DeletedAt">Deletion timestamp.</param>
public sealed record ProductAttributes(
    string Name,
    string? Description,
    decimal Price,
    Guid CategoryId,
    bool IsActive,
    DateTimeOffset? DeletedAt);
