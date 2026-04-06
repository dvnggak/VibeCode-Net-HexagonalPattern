// -----------------------------------------------------------------------------------
// Filename: CreateCategoryCommandValidatorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using FluentValidation.TestHelper;
using NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Categories;

/// <summary>
/// Tests for CreateCategoryCommandValidator.
/// </summary>
[TestFixture]
public sealed class CreateCategoryCommandValidatorTests
{
    private CreateCategoryCommandValidator? _validator;

    /// <summary>
    /// Setup
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _validator = new CreateCategoryCommandValidator();
    }

    /// <summary>
    /// Should_Have_Error_When_Name_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        // Arrange
        var command = new CreateCategoryCommand(string.Empty, "Description");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Should_Have_Error_When_Name_Exceeds_MaxLength
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Name_Exceeds_MaxLength()
    {
        // Arrange
        var longName = new string('A', 201);
        var command = new CreateCategoryCommand(longName, "Description");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Should_Not_Have_Error_When_Name_Is_Valid
    /// </summary>
    [Test]
    public void Should_Not_Have_Error_When_Name_Is_Valid()
    {
        // Arrange
        var command = new CreateCategoryCommand("Valid Name", "Description");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Should_Have_Error_When_Description_Is_Empty_And_ApiVersion_Is_2
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Description_Is_Empty_And_ApiVersion_Is_2()
    {
        // Arrange
        var command = new CreateCategoryCommand("Name", string.Empty) { ApiVersion = "2.0" };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    /// <summary>
    /// Should_Have_Error_When_Description_Exceeds_MaxLength_And_ApiVersion_Is_2
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Description_Exceeds_MaxLength_And_ApiVersion_Is_2()
    {
        // Arrange
        var longDescription = new string('A', 501);
        var command = new CreateCategoryCommand("Name", longDescription) { ApiVersion = "2.0" };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    /// <summary>
    /// Should_Not_Have_Error_When_Description_Is_Empty_And_ApiVersion_Is_1
    /// </summary>
    [Test]
    public void Should_Not_Have_Error_When_Description_Is_Empty_And_ApiVersion_Is_1()
    {
        // Arrange
        var command = new CreateCategoryCommand("Name", string.Empty) { ApiVersion = "1.0" };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Description);
    }
}
