// -----------------------------------------------------------------------------------
// Filename: Group.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Web.Infrastructure.Filters;

namespace NetCa.Web.Endpoints.Categories;

/// <summary>
/// Group configuration for Category endpoints.
/// </summary>
public sealed class CategoriesGroup : Group
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoriesGroup"/> class.
    /// </summary>
    public CategoriesGroup()
    {
        Configure("/api/categories", ep =>
        {
            ep.Description(x => x
                .Produces(401)
                .Produces(403));
            ep.PreProcessor<FastEndpointsAuthorizeFilter>(0);
        });
    }
}
