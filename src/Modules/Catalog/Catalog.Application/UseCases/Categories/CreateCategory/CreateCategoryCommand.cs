// -----------------------------------------------------------------------------------
// Filename: CreateCategoryCommand.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;

/// <summary>
/// Command to create a Category.
/// </summary>
public sealed record CreateCategoryCommand(
    string Name,
    string? Description) : ICommand<CategoryDto>
{
    /// <summary>
    /// Gets or sets apiVersion
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("api-version")]
    public string? ApiVersion { get; set; }
}
