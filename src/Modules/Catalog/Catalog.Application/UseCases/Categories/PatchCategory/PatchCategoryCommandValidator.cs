// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.PatchCategory;

/// <summary>
/// Validator for PatchCategoryCommand.
/// </summary>
public sealed class PatchCategoryCommandValidator : Validator<PatchCategoryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PatchCategoryCommandValidator"/> class.
    /// </summary>
    public PatchCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id is required.");

        RuleFor(x => x.Name)
            .MaximumLength(100)
            .When(x => x.Name is not null)
            .WithMessage("Name must not exceed 100 characters.");

        RuleFor(x => x)
            .Must(x => x.Name is not null || x.Description is not null || x.IsActive is not null)
            .WithMessage("At least one field must be provided for update.");
    }
}
