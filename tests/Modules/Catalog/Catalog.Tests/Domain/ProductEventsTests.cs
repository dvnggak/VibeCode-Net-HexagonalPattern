// -----------------------------------------------------------------------------------
// Filename: ProductEventsTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Tests.Domain;

/// <summary>
/// Tests for Product events ensuring all fields are included.
/// </summary>
[TestFixture]
public class ProductEventsTests
{
    private sealed record TestProduct : Product;

    /// <summary>
    /// Verifies adding and clearing <see cref="Product"/> domain events.
    /// </summary>
    [Test]
    public void Product_DomainEvents_CanAddAndClear()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Electrical", Description = "Kategori electrical" };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Alternator",
            CategoryId = category.Id,
            Category = category,
            CreatedBy = "tester",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductCreatedEvent(product);
        product.AddDomainEvent(evt);

        product.DomainEvents.Count.ShouldBe(1);
        product.DomainEvents.ShouldContain(evt);

        product.ClearDomainEvents();
        product.DomainEvents.Count.ShouldBe(0);
    }

    /// <summary>
    /// Verifies that <see cref="ProductCreatedEvent"/> carries the created <see cref="Product"/>
    /// and all relevant fields are populated.
    /// </summary>
    [Test]
    public void ProductCreatedEvent_HoldsProduct_AllFieldsFilled()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            Description = "Kategori filter",
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Air Filter",
            Description = "Filter udara",
            Price = 150.00m,
            CategoryId = category.Id,
            Category = category,
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };

        var evt = new ProductCreatedEvent(product);
        evt.Item.ShouldBe(product);
        product.Id.ShouldNotBe(Guid.Empty);
        product.Name.ShouldBe("Air Filter");
        product.Price.ShouldBe(150.00m);
        product.CategoryId.ShouldBe(category.Id);
        product.Category.ShouldBe(category);
        product.CreatedBy.ShouldBe("creator");
        product.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that <see cref="ProductUpdatedEvent"/> carries the updated <see cref="Product"/>
    /// and audit fields are populated.
    /// </summary>
    [Test]
    public void ProductUpdatedEvent_HoldsProduct_AllFieldsFilled()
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
            Description = "Busi",
            Price = 75.50m,
            CategoryId = category.Id,
            Category = category,
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-20),
            UpdatedBy = "updater",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductUpdatedEvent(product);
        evt.Item.ShouldBe(product);
        product.UpdatedBy.ShouldBe("updater");
        product.UpdatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="ProductActivatedEvent"/> carries the <see cref="Product"/> with active status.
    /// </summary>
    [Test]
    public void ProductActivatedEvent_HoldsProduct_AllFieldsFilled()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Hydraulic" };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Hydraulic Pump",
            Description = "Pompa hydraulic",
            Price = 999.99m,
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
    /// Verifies that <see cref="ProductDeactivatedEvent"/> carries the <see cref="Product"/> with inactive status.
    /// </summary>
    [Test]
    public void ProductDeactivatedEvent_HoldsProduct_AllFieldsFilled()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Electrical" };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Alternator",
            Description = "Alternator",
            Price = 500.00m,
            CategoryId = category.Id,
            Category = category,
            IsActive = false,
            UpdatedBy = "operator",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductDeactivatedEvent(product);
        evt.Item.ShouldBe(product);
        product.IsActive.ShouldBeFalse();
        product.UpdatedBy.ShouldBe("operator");
    }

    /// <summary>
    /// Verifies that <see cref="ProductDeletedEvent"/> carries the deleted <see cref="Product"/>
    /// and delete audit fields are populated.
    /// </summary>
    [Test]
    public void ProductDeletedEvent_HoldsProduct_AllFieldsFilled()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Brake Pad",
            Description = "Kampas rem",
            Price = 200.00m,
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
    /// Verifies that <see cref="ProductRestoredEvent"/> carries the restored <see cref="Product"/>
    /// and delete audit fields are cleared.
    /// </summary>
    [Test]
    public void ProductRestoredEvent_HoldsProduct_AllFieldsFilled()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Filters" };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Air Filter",
            Description = "Filter udara",
            Price = 150.00m,
            CategoryId = category.Id,
            Category = category,
            DeletedBy = null,
            DeletedAt = null,
            UpdatedBy = "restorer",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new ProductRestoredEvent(product);
        evt.Item.ShouldBe(product);
        product.DeletedAt.ShouldBeNull();
        product.DeletedBy.ShouldBeNull();
        product.UpdatedBy.ShouldBe("restorer");
    }
}
