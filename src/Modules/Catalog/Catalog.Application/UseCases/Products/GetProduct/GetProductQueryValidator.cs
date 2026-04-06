// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Products.GetProduct;

/// <summary>
/// Validator for GetProductQuery.
/// </summary>
public sealed class GetProductQueryValidator : AbstractValidator<GetProductQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetProductQueryValidator"/> class.
    /// </summary>
    public GetProductQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
