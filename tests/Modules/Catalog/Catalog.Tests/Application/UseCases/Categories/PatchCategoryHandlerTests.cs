// -----------------------------------------------------------------------------------
// Filename: PatchCategoryHandlerTests.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Application.UseCases.Categories.PatchCategory;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Categories;

/// <summary>
/// Tests for PatchCategoryHandler.
/// </summary>
public sealed class PatchCategoryHandlerTests
{
    private ICategoryRepository _repository = null!;
    private CategoryMapper _mapper = null!;
    private PatchCategoryHandler _handler = null!;

    /// <summary>
    /// Setup.
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _repository = Substitute.For<ICategoryRepository>();
        _mapper = new CategoryMapper();
        _handler = new PatchCategoryHandler(_repository, _mapper);
    }

    /// <summary>
    /// ExecuteAsync_Updates_Name_And_Description.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task ExecuteAsync_Updates_Name_And_Description()
    {
        // Arrange
        var id = Guid.NewGuid();
        var category = new Category { Id = id, Name = "Old Name", Description = "Old Desc" };
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(category);
        _repository.UpdateAsync(Arg.Any<Category>(), Arg.Any<CancellationToken>()).Returns(call => call.Arg<Category>());

        var command = new PatchCategoryCommand(id, Name: "New Name", Description: "New Desc");

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None).ConfigureAwait(false);

        // Assert
        result.Id.ShouldBe(id);
        result.Name.ShouldBe("New Name");
        result.Description.ShouldBe("New Desc");
        await _repository.Received(1).UpdateAsync(Arg.Is<Category>(c => c.Name == "New Name" && c.Description == "New Desc"), Arg.Any<CancellationToken>()).ConfigureAwait(false);
    }

    /// <summary>
    /// ExecuteAsync_Activate_Deactivate_Works.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task ExecuteAsync_Activate_Deactivate_Works()
    {
        // Arrange
        var id = Guid.NewGuid();
        var category = new Category { Id = id, Name = "Name", IsActive = false };
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(category);
        _repository.UpdateAsync(Arg.Any<Category>(), Arg.Any<CancellationToken>()).Returns(call => call.Arg<Category>());

        // Act - Activate
        var activateCmd = new PatchCategoryCommand(id, IsActive: true);
        var activated = await _handler.ExecuteAsync(activateCmd, CancellationToken.None).ConfigureAwait(false);

        // Assert
        activated.IsActive.ShouldBeTrue();

        // Act - Deactivate
        var deactivateCmd = new PatchCategoryCommand(id, IsActive: false);
        var deactivated = await _handler.ExecuteAsync(deactivateCmd, CancellationToken.None).ConfigureAwait(false);

        // Assert
        deactivated.IsActive.ShouldBeFalse();
    }

    /// <summary>
    /// ExecuteAsync_ThrowsWarning_WhenNotFound.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task ExecuteAsync_ThrowsWarning_WhenNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Category?)null);

        var command = new PatchCategoryCommand(id, Name: "New Name");

        // Act & Assert
        await Should.ThrowAsync<NotFoundException>(() => _handler.ExecuteAsync(command, CancellationToken.None)).ConfigureAwait(false);
    }
}
