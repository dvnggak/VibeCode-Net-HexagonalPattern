// -----------------------------------------------------------------------------------
// Filename: Group.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Web.Infrastructure.Filters;

namespace NetCa.Web.Endpoints.Development;

/// <summary>
/// Group configuration for Development endpoints.
/// </summary>
public sealed class DevelopmentGroup : Group
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DevelopmentGroup"/> class.
    /// </summary>
    public DevelopmentGroup()
    {
        Configure("/api/development", ep =>
        {
            ep.Description(x => x
                .Produces(404));
            ep.PreProcessor<FastEndpointsDevelopmentFilter>(0);
        });
    }
}
