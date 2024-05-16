// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;

namespace NetCa.Domain.Constants;

/// <summary>
/// EventHubConstants
/// </summary>
public abstract class EventHubConstants
{
    /// <summary>
    /// ConsumerList
    /// </summary>
    public static readonly IReadOnlyDictionary<string, (string, bool)> ConsumerJobList =
        new Dictionary<string, (string, bool)> { };
}
