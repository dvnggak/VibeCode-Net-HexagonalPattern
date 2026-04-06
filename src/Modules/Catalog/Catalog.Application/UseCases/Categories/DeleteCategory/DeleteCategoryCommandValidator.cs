// -----------------------------------------------------------------------------------
// Filename: DeleteCategoryCommandValidator.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.DeleteCategory;

/// <summary>
/// Validator for DeleteCategoryCommand.
/// </summary>
public sealed class DeleteCategoryCommandValidator : AbstractValidator<DeleteCategoryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteCategoryCommandValidator"/> class.
    /// </summary>
    public DeleteCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
