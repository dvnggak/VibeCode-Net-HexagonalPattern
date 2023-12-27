// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using NetCa.Domain.Common;

namespace NetCa.Domain.Entities;

/// <summary>
/// TodoItem
/// </summary>
public record TodoItem : BaseAuditableEntity
{
    /// <summary>
    /// Gets or sets Title
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets Description
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets StartDate
    /// </summary>
    public DateOnly StartDate { get; set; }
}
