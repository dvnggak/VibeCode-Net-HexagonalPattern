// -----------------------------------------------------------------------------------
// Filename: RestoreProductCommandValidatorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using FluentValidation.TestHelper;
using NetCa.Modules.Catalog.Application.UseCases.Products.RestoreProduct;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Products;

/// <summary>
/// Tests for RestoreProductCommandValidator.
/// </summary>
[TestFixture]
public sealed class RestoreProductCommandValidatorTests
{
    private RestoreProductCommandValidator _validator = null!;

    /// <summary>
    /// Setup
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _validator = new RestoreProductCommandValidator();
    }

    /// <summary>
    /// Should_Have_Error_When_Id_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Id_Is_Empty()
    {
        var command = new RestoreProductCommand(Guid.Empty);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    /// <summary>
    /// Should_Not_Have_Error_When_Id_Is_Valid
    /// </summary>
    [Test]
    public void Should_Not_Have_Error_When_Id_Is_Valid()
    {
        var command = new RestoreProductCommand(Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
