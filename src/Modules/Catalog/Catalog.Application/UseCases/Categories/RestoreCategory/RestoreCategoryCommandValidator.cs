// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.RestoreCategory;

/// <summary>
/// Validator for RestoreCategoryCommand.
/// </summary>
public sealed class RestoreCategoryCommandValidator : AbstractValidator<RestoreCategoryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RestoreCategoryCommandValidator"/> class.
    /// </summary>
    public RestoreCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
