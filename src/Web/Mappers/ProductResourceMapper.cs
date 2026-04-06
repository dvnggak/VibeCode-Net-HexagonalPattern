// -----------------------------------------------------------------------------------
// Filename: ProductResourceMapper.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Dtos;
using NetCa.Web.Models;
using Riok.Mapperly.Abstractions;

namespace NetCa.Web.Mappers;

/// <summary>
///  Mapper for ProductDto to ProductAttributes.
/// </summary>
[Mapper]
public partial class ProductResourceMapper
{
    /// <summary>
    /// Maps a ProductDto to ProductAttributes.
    /// </summary>
    /// <param name="dto">The product DTO.</param>
    /// <returns>The product attributes.</returns>
    [MapperIgnoreSource(nameof(ProductDto.Id))]
    private partial ProductAttributes ToAttributes(ProductDto dto);

    /// <summary>
    /// Maps a ProductDto to a JsonApiResource.
    /// </summary>
    /// <param name="dto">The product DTO.</param>
    /// <returns>The JSON:API resource.</returns>
    public JsonApiResource<ProductAttributes> ToResource(ProductDto dto)
    {
        return new JsonApiResource<ProductAttributes>(
            "products",
            dto.Id.ToString(),
            ToAttributes(dto));
    }
}
