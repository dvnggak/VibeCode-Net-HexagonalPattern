// -----------------------------------------------------------------------------------
// Filename: DeleteCategoryCommandValidatorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using FluentValidation.TestHelper;
using NetCa.Modules.Catalog.Application.UseCases.Categories.DeleteCategory;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Categories;

/// <summary>
/// Tests for DeleteCategoryCommandValidator.
/// </summary>
[TestFixture]
public sealed class DeleteCategoryCommandValidatorTests
{
    private DeleteCategoryCommandValidator _validator = null!;

    /// <summary>
    /// Setup
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _validator = new DeleteCategoryCommandValidator();
    }

    /// <summary>
    /// Should_Have_Error_When_Id_Is_Empty
    /// </summary>
    [Test]
    public void Should_Have_Error_When_Id_Is_Empty()
    {
        var command = new DeleteCategoryCommand(Guid.Empty, "Tester");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    /// <summary>
    /// Should_Not_Have_Error_When_Id_Is_Valid
    /// </summary>
    [Test]
    public void Should_Not_Have_Error_When_Id_Is_Valid()
    {
        var command = new DeleteCategoryCommand(Guid.NewGuid(), "Tester");
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
