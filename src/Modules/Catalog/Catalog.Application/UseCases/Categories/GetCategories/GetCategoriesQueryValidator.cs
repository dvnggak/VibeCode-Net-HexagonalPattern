// -----------------------------------------------------------------------------------
// Filename: GetCategoriesQueryValidator.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategories;

/// <summary>
/// Validator for GetCategoriesQuery.
/// </summary>
public sealed class GetCategoriesQueryValidator : AbstractValidator<GetCategoriesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetCategoriesQueryValidator"/> class.
    /// </summary>
    public GetCategoriesQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(100);
    }
}
