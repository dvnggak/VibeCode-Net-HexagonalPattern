// -----------------------------------------------------------------------------------
// Filename: CategoryResourceMapper.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Dtos;
using NetCa.Web.Models;
using Riok.Mapperly.Abstractions;

namespace NetCa.Web.Mappers;

/// <summary>
///  Mapper for CategoryDto to CategoryAttributes.
/// </summary>
[Mapper]
public partial class CategoryResourceMapper
{
    /// <summary>
    /// Maps a CategoryDto to CategoryAttributes.
    /// </summary>
    /// <param name="dto">The category DTO.</param>
    /// <returns>The category attributes.</returns>
    [MapperIgnoreSource(nameof(CategoryDto.Id))]
    private partial CategoryAttributes ToAttributes(CategoryDto dto);

    /// <summary>
    /// Maps a CategoryDto to a JsonApiResource.
    /// </summary>
    /// <param name="dto">The category DTO.</param>
    /// <returns>The JSON:API resource.</returns>
    public JsonApiResource<CategoryAttributes> ToResource(CategoryDto dto)
    {
        return new JsonApiResource<CategoryAttributes>(
            "categories",
            dto.Id.ToString(),
            ToAttributes(dto));
    }
}
