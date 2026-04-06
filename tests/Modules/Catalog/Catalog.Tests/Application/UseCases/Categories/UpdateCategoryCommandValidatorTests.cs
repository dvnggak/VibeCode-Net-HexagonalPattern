// -----------------------------------------------------------------------------------
// Filename: UpdateCategoryCommandValidatorTests.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using FluentValidation.TestHelper;
using NetCa.Modules.Catalog.Application.UseCases.Categories.UpdateCategory;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Categories;

/// <summary>
/// Tests for UpdateCategoryCommandValidator.
/// </summary>
[TestFixture]
public sealed class UpdateCategoryCommandValidatorTests
{
    private UpdateCategoryCommandValidator _validator = null!;

    /// <summary>
    /// Setup
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _validator = new UpdateCategoryCommandValidator();
    }

    /// <summary>
    /// Should_Have_Error_When_Id_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Id_Is_Empty()
    {
        var command = new UpdateCategoryCommand(Guid.Empty, "Name", "Desc");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    /// <summary>
    /// Should_Have_Error_When_Name_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var command = new UpdateCategoryCommand(Guid.NewGuid(), string.Empty, "Desc");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Should_Have_Error_When_Name_Exceeds_MaxLength
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Name_Exceeds_MaxLength()
    {
        var command = new UpdateCategoryCommand(Guid.NewGuid(), new string('A', 201), "Desc");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Should_Not_Have_Error_When_Valid
    /// </summary>
    [Test]
    public void Should_Not_Have_Error_When_Valid()
    {
        var command = new UpdateCategoryCommand(Guid.NewGuid(), "Valid Name", "Desc");
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
