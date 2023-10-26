// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;

namespace NetCa.Domain.Constants;
public abstract class ConstantsEventHub
{
    /// <summary>
    /// EventHub
    /// </summary>
    public const string EventHub = "dad";

    /// <summary>
    /// EventHubNameFileProcessing
    /// </summary>
    public const string EventHubName = "dad_netca";

    /// <summary>
    /// ConsumerList
    /// </summary>
    public static readonly IReadOnlyDictionary<string, (string, bool)> ConsumerJobList = new Dictionary<string, (string, bool)>
    {
    };

}
