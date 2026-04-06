// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Products.PatchProduct;

/// <summary>
/// Validator for PatchProductCommand.
/// </summary>
public sealed class PatchProductCommandValidator : Validator<PatchProductCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PatchProductCommandValidator"/> class.
    /// </summary>
    public PatchProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id is required.");

        RuleFor(x => x.Name)
            .MaximumLength(200)
            .When(x => x.Name is not null)
            .WithMessage("Name must not exceed 200 characters.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Price.HasValue)
            .WithMessage("Price must be non-negative.");

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .When(x => x.CategoryId.HasValue)
            .WithMessage("CategoryId must be a valid GUID.");

        RuleFor(x => x)
            .Must(x => x.Name is not null || x.Description is not null || x.Price.HasValue || x.CategoryId.HasValue || x.IsActive.HasValue)
            .WithMessage("At least one field must be provided for update.");
    }
}
