// -----------------------------------------------------------------------------------
// Filename: EventTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Tests.Domain;

/// <summary>
/// Unit tests for event classes in the Catalog domain.
/// </summary>
[TestFixture]
public class EventTests
{
    /// <summary>
    /// Tests that the <see cref="CategoryCreatedEvent"/> correctly holds a reference to the created <see cref="Category"/>.
    /// </summary>
    [Test]
    public void CategoryCreatedEvent_HoldsCategory()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Filters", Description = "Kategori filter" };

        var evt = new CategoryCreatedEvent(category);
        evt.Item.ShouldBe(category);
    }

    /// <summary>
    /// Tests that the <see cref="ProductCreatedEvent"/> correctly holds a reference to the created <see cref="Product"/>.
    /// </summary>
    [Test]
    public void ProductCreatedEvent_HoldsProduct()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Lubricants",
            Description = "Kategori pelumas",
            CreatedBy = "tester",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Engine Oil",
            Description = "Pelumas mesin",
            Price = 99.99m,
            CategoryId = category.Id,
            Category = category,
            CreatedBy = "tester",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductCreatedEvent(product);
        evt.Item.ShouldBe(product);
    }

    private sealed record TestProduct : Product;

    /// <summary>
    /// Verifies that <see cref="CategoryUpdatedEvent"/> carries the updated <see cref="Category"/>
    /// and audit fields are populated.
    /// </summary>
    [Test]
    public void CategoryUpdatedEvent_HoldsCategory_WithAudit()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            Description = "Kategori filter",
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedBy = "updater",
            UpdatedAt = DateTimeOffset.UtcNow.AddMinutes(5)
        };

        var evt = new CategoryUpdatedEvent(category);
        evt.Item.ShouldBe(category);
        category.UpdatedBy.ShouldBe("updater");
        category.UpdatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="ProductUpdatedEvent"/> carries the updated <see cref="Product"/>
    /// and audit fields are populated.
    /// </summary>
    [Test]
    public void ProductUpdatedEvent_HoldsProduct_WithAudit()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Engine",
            Description = "Kategori engine",
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Spark Plug",
            CategoryId = category.Id,
            Category = category,
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedBy = "updater",
            UpdatedAt = DateTimeOffset.UtcNow.AddMinutes(10)
        };

        var evt = new ProductUpdatedEvent(product);
        evt.Item.ShouldBe(product);
        product.UpdatedBy.ShouldBe("updater");
        product.UpdatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="CategoryActivatedEvent"/> sets the <see cref="Category"/> status to active.
    /// </summary>
    [Test]
    public void CategoryActivatedEvent_SetsActive()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Hydraulic",
            IsActive = true,
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryActivatedEvent(category);
        evt.Item.ShouldBe(category);
        category.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that <see cref="ProductActivatedEvent"/> sets the <see cref="Product"/> status to active.
    /// </summary>
    [Test]
    public void ProductActivatedEvent_SetsActive()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Hydraulic" };
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Hydraulic Pump",
            CategoryId = category.Id,
            Category = category,
            IsActive = true,
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductActivatedEvent(product);
        evt.Item.ShouldBe(product);
        product.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that <see cref="CategoryDeactivatedEvent"/> sets the <see cref="Category"/> status to inactive.
    /// </summary>
    [Test]
    public void CategoryDeactivatedEvent_SetsInactive()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Electrical",
            IsActive = false,
            UpdatedBy = "operator",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryDeactivatedEvent(category);
        evt.Item.ShouldBe(category);
        category.IsActive.ShouldBeFalse();
    }

    /// <summary>
    /// Verifies that <see cref="ProductDeactivatedEvent"/> sets the <see cref="Product"/> status to inactive.
    /// </summary>
    [Test]
    public void ProductDeactivatedEvent_SetsInactive()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Electrical" };
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Alternator",
            CategoryId = category.Id,
            Category = category,
            IsActive = false,
            UpdatedBy = "operator",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductDeactivatedEvent(product);
        evt.Item.ShouldBe(product);
        product.IsActive.ShouldBeFalse();
    }

    /// <summary>
    /// Verifies that <see cref="CategoryDeletedEvent"/> carries the deleted <see cref="Category"/>
    /// and delete audit fields are populated.
    /// </summary>
    [Test]
    public void CategoryDeletedEvent_HoldsCategory_WithAudit()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            DeletedBy = "deleter",
            DeletedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryDeletedEvent(category);
        evt.Item.ShouldBe(category);
        category.DeletedBy.ShouldBe("deleter");
        category.DeletedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="ProductDeletedEvent"/> carries the deleted <see cref="Product"/>
    /// and that delete audit fields are populated.
    /// </summary>
    [Test]
    public void ProductDeletedEvent_HoldsProduct_WithAudit()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Brake Pad",
            CategoryId = Guid.NewGuid(),
            DeletedBy = "deleter",
            DeletedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductDeletedEvent(product);
        evt.Item.ShouldBe(product);
        product.DeletedBy.ShouldBe("deleter");
        product.DeletedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="CategoryRestoredEvent"/> carries the restored <see cref="Category"/>
    /// and clears delete audit fields.
    /// </summary>
    [Test]
    public void CategoryRestoredEvent_HoldsCategory()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            DeletedAt = null,
            DeletedBy = null,
            UpdatedBy = "restorer",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryRestoredEvent(category);
        evt.Item.ShouldBe(category);
        category.DeletedAt.ShouldBeNull();
        category.DeletedBy.ShouldBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="ProductRestoredEvent"/> carries the restored <see cref="Product"/>
    /// and clears delete audit fields.
    /// </summary>
    [Test]
    public void ProductRestoredEvent_HoldsProduct()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Brake Pad",
            CategoryId = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null,
            UpdatedBy = "restorer",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductRestoredEvent(product);
        evt.Item.ShouldBe(product);
        product.DeletedAt.ShouldBeNull();
        product.DeletedBy.ShouldBeNull();
    }
}
