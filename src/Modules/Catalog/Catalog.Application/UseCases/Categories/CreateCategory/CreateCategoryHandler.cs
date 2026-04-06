// -----------------------------------------------------------------------------------
// Filename: CreateCategoryHandler.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;
using NetCa.Modules.Catalog.Domain.ValueObjects;

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;

/// <summary>
/// Handler for CreateCategoryCommand.
/// </summary>
public sealed class CreateCategoryHandler(
    ICategoryRepository repository,
    CategoryMapper mapper)
    : ICommandHandler<CreateCategoryCommand, CategoryDto>
{
    /// <summary>
    /// Executes the command to create a new Category.
    /// </summary>
    /// <param name="cmd">The create command.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The created category DTO.</returns>
    public async Task<CategoryDto> ExecuteAsync(CreateCategoryCommand cmd, CancellationToken ct)
    {
        // Use entity factory method for rich domain model
        var category = Category.Create(
            new CategoryName(cmd.Name),
            cmd.Description);

        var created = await repository.CreateAsync(category, ct).ConfigureAwait(false);
        return mapper.ToDto(created);
    }
}
