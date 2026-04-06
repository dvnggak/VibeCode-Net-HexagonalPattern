// -----------------------------------------------------------------------------------
// Filename: GetProductQueryValidatorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using FluentValidation.TestHelper;
using NetCa.Modules.Catalog.Application.UseCases.Products.GetProduct;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Products;

/// <summary>
/// Tests for GetProductQueryValidator.
/// </summary>
[TestFixture]
public sealed class GetProductQueryValidatorTests
{
    private GetProductQueryValidator _validator = null!;

    /// <summary>
    /// Setup
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _validator = new GetProductQueryValidator();
    }

    /// <summary>
    /// Should_Have_Error_When_Id_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Id_Is_Empty()
    {
        var query = new GetProductQuery(Guid.Empty);
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    /// <summary>
    /// Should_Not_Have_Error_When_Id_Is_Valid
    /// </summary>
    [Test]
    public void Should_Not_Have_Error_When_Id_Is_Valid()
    {
        var query = new GetProductQuery(Guid.NewGuid());
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
