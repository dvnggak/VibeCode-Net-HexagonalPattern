// -----------------------------------------------------------------------------------
// Filename: EndpointGroupBase.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Web.Infrastructure;

/// <summary>
/// Base class for endpoint groups.
/// </summary>
public abstract class EndpointGroupBase
{
    /// <summary>
    /// Gets the name of the endpoint group.
    /// </summary>
    public virtual string? GroupName { get; }

    /// <summary>
    /// Maps the endpoints in the group.
    /// </summary>
    /// <param name="groupBuilder"></param>
    public abstract void Map(RouteGroupBuilder groupBuilder);
}
