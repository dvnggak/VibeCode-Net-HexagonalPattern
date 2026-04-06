// -----------------------------------------------------------------------------------
// Filename: CreateProductCommandValidatorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using FluentValidation.TestHelper;
using NetCa.Modules.Catalog.Application.UseCases.Products.CreateProduct;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Products;

/// <summary>
/// Tests for CreateProductCommandValidator.
/// </summary>
[TestFixture]
public sealed class CreateProductCommandValidatorTests
{
    private CreateProductCommandValidator _validator = null!;

    /// <summary>
    /// Setup
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _validator = new CreateProductCommandValidator();
    }

    /// <summary>
    /// Should_Have_Error_When_Name_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var command = new CreateProductCommand(string.Empty, "Desc", 100, Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Should_Have_Error_When_Name_Exceeds_MaxLength
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Name_Exceeds_MaxLength()
    {
        var command = new CreateProductCommand(new string('A', 201), "Desc", 100, Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Should_Have_Error_When_Price_Is_Negative
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Price_Is_Negative()
    {
        var command = new CreateProductCommand("Name", "Desc", -1, Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    /// <summary>
    /// Should_Have_Error_When_CategoryId_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_CategoryId_Is_Empty()
    {
        var command = new CreateProductCommand("Name", "Desc", 100, Guid.Empty);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.CategoryId);
    }

    /// <summary>
    /// Should_Not_Have_Error_When_Valid
    /// </summary>
    [Test]
    public void Should_Not_Have_Error_When_Valid()
    {
        var command = new CreateProductCommand("Product", "Desc", 100, Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
