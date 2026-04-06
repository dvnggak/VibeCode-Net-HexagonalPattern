// -----------------------------------------------------------------------------------
// Filename: CategoryAttributes.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Web.Models;

/// <summary>
/// Category resource attributes.
/// </summary>
/// <param name="Name">Category name.</param>
/// <param name="Description">Category description.</param>
/// <param name="IsActive">Whether category is active.</param>
/// <param name="DeletedAt">Deletion timestamp.</param>
public sealed record CategoryAttributes(
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset? DeletedAt);
