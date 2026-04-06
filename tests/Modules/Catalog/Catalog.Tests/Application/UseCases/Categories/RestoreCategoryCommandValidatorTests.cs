// -----------------------------------------------------------------------------------
// Filename: RestoreCategoryCommandValidatorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using FluentValidation.TestHelper;
using NetCa.Modules.Catalog.Application.UseCases.Categories.RestoreCategory;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Categories;

/// <summary>
/// Tests for RestoreCategoryCommandValidator.
/// </summary>
[TestFixture]
public sealed class RestoreCategoryCommandValidatorTests
{
    private RestoreCategoryCommandValidator _validator = null!;

    /// <summary>
    /// Setup
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _validator = new RestoreCategoryCommandValidator();
    }

    /// <summary>
    /// Should_Have_Error_When_Id_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Id_Is_Empty()
    {
        var command = new RestoreCategoryCommand(Guid.Empty);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    /// <summary>
    /// Should_Not_Have_Error_When_Id_Is_Valid
    /// </summary>
    [Test]
    public void Should_Not_Have_Error_When_Id_Is_Valid()
    {
        var command = new RestoreCategoryCommand(Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
