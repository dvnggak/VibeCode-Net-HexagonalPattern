// -----------------------------------------------------------------------------------
// Filename: Group.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Web.Infrastructure.Filters;

namespace NetCa.Web.Endpoints.Products;

/// <summary>
/// Endpoint group for Products.
/// </summary>
public sealed class ProductsGroup : Group
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductsGroup"/> class with base path and access configuration.
    /// </summary>
    public ProductsGroup()
    {
        Configure("/api/products", ep =>
        {
            ep.Description(x => x
                .Produces(401)
                .Produces(403));
            ep.PreProcessor<FastEndpointsAuthorizeFilter>(0);
        });
    }
}
