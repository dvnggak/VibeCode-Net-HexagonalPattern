// -----------------------------------------------------------------------------------
// Filename: PagedResult.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Domain.Common.Models;

/// <summary>
/// Generic paged result.
/// </summary>
/// <typeparam name="T">Type of the item.</typeparam>
public sealed record PagedResult<T>
{
    /// <summary>
    /// Gets the items on the current page.
    /// </summary>
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();

    /// <summary>
    /// Gets the total number of items without paging.
    /// </summary>
    public long TotalCount { get; init; }

    /// <summary>
    /// Gets the current page number.
    /// </summary>
    public int PageNumber { get; init; }

    /// <summary>
    /// Gets the current page size.
    /// </summary>
    public int PageSize { get; init; }
}
