// -----------------------------------------------------------------------------------
// Filename: GetCategoryQueryValidator.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategory;

/// <summary>
/// Validator for GetCategoryQuery.
/// </summary>
public sealed class GetCategoryQueryValidator : AbstractValidator<GetCategoryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetCategoryQueryValidator"/> class.
    /// </summary>
    public GetCategoryQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
