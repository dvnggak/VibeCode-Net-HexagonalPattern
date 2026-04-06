// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Products.RestoreProduct;

/// <summary>
/// Validator for RestoreProductCommand.
/// </summary>
public sealed class RestoreProductCommandValidator : AbstractValidator<RestoreProductCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RestoreProductCommandValidator"/> class.
    /// </summary>
    public RestoreProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
