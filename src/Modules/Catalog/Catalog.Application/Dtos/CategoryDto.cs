// -----------------------------------------------------------------------------------
// Filename: CategoryDto.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.Dtos;

/// <summary>
/// DTO for Category.
/// </summary>
public sealed record CategoryDto
{
    /// <summary>
    /// Gets category Identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets category Name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets category Description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets a value indicating whether the category is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets the date and time when the category was deleted.
    /// </summary>
    public DateTimeOffset? DeletedAt { get; init; }
}
