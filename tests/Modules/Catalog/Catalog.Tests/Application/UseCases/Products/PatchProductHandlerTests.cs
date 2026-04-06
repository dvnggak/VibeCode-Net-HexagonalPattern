// -----------------------------------------------------------------------------------
// Filename: PatchProductHandlerTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Application.UseCases.Products.PatchProduct;

namespace NetCa.Modules.Catalog.Tests.Application.UseCases.Products;

/// <summary>
/// Tests for PatchProductHandler.
/// </summary>
public sealed class PatchProductHandlerTests
{
    private IProductRepository _repository = null!;
    private ProductMapper _mapper = null!;
    private PatchProductHandler _handler = null!;

    /// <summary>
    /// Setup.
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _repository = Substitute.For<IProductRepository>();
        _mapper = new ProductMapper();
        _handler = new PatchProductHandler(_repository, _mapper);
    }

    /// <summary>
    /// ExecuteAsync_Updates_All_Fields.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task ExecuteAsync_Updates_All_Fields()
    {
        // Arrange
        var id = Guid.NewGuid();
        var catId = Guid.NewGuid();
        var newCatId = Guid.NewGuid();
        var product = new Product { Id = id, CategoryId = catId, Name = "Old Name", Description = "Old Desc", Price = 10m };
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(product);
        _repository.UpdateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>()).Returns(call => call.Arg<Product>());

        var command = new PatchProductCommand(id, Name: "New Name", Description: "New Desc", Price: 20m, CategoryId: newCatId);

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None).ConfigureAwait(false);

        // Assert
        result.Id.ShouldBe(id);
        result.Name.ShouldBe("New Name");
        result.Description.ShouldBe("New Desc");
        result.Price.ShouldBe(20m);
        result.CategoryId.ShouldBe(newCatId);
        await _repository.Received(1).UpdateAsync(
            Arg.Is<Product>(p =>
                p.Name == "New Name" &&
                p.Description == "New Desc" &&
                p.Price == 20m &&
                p.CategoryId == newCatId),
            Arg.Any<CancellationToken>())
            .ConfigureAwait(false);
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
        var product = new Product { Id = id, Name = "Name", IsActive = false, Price = 10m, CategoryId = Guid.NewGuid() };
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(product);
        _repository.UpdateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>()).Returns(call => call.Arg<Product>());

        // Act - Activate
        var activateCmd = new PatchProductCommand(id, IsActive: true);
        var activated = await _handler.ExecuteAsync(activateCmd, CancellationToken.None).ConfigureAwait(false);

        // Assert
        activated.IsActive.ShouldBeTrue();

        // Act - Deactivate
        var deactivateCmd = new PatchProductCommand(id, IsActive: false);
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
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Product?)null);

        var command = new PatchProductCommand(id, Name: "New Name");

        // Act & Assert
        await Should.ThrowAsync<NotFoundException>(() => _handler.ExecuteAsync(command, CancellationToken.None)).ConfigureAwait(false);
    }
}
