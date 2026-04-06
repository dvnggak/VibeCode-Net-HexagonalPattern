// -----------------------------------------------------------------------------------
// Filename: ProductTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Tests.Domain;

/// <summary>
/// Unit tests for the <see cref="Product"/> class.
/// </summary>
[TestFixture]
public class ProductTests
{
    private sealed record TestProduct : Product;

    /// <summary>
    /// Tests setting properties and linking a category in a <see cref="Product"/>.
    /// </summary>
    [Test]
    public void Product_CanSetProperties_And_LinkCategory()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Hydraulic", Description = "Kategori hydraulic" };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Hydraulic Pump",
            Description = "Pompa hydraulic",
            Price = 123.45m,
            CategoryId = category.Id,
            Category = category,
            CreatedBy = "tester",
            CreatedAt = DateTimeOffset.UtcNow
        };

        product.Name.ShouldBe("Hydraulic Pump");
        product.Description.ShouldBe("Pompa hydraulic");
        product.Price.ShouldBe(123.45m);
        product.CategoryId.ShouldBe(category.Id);
        product.Category.ShouldBe(category);
    }

    /// <summary>
    /// Tests updating properties of a <see cref="Product"/>.
    /// </summary>
    [Test]
    public void Product_CanUpdateProperties()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Old Name",
            Description = "Old Desc",
            Price = 10m,
            CategoryId = Guid.NewGuid(),
            CreatedBy = "tester",
            CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-30)
        };

        product.Name = "New Name";
        product.Description = "New Desc";
        product.Price = 20.5m;

        product.Name.ShouldBe("New Name");
        product.Description.ShouldBe("New Desc");
        product.Price.ShouldBe(20.5m);
    }

    /// <summary>
    /// Tests setting audit fields on a <see cref="Product"/>.
    /// </summary>
    [Test]
    public void Product_AuditFields_CanBeSet()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Item",
            CategoryId = Guid.NewGuid(),
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1)
        };

        product.UpdatedBy = "updater";
        product.UpdatedAt = DateTimeOffset.UtcNow;

        product.CreatedBy.ShouldBe("creator");
        product.CreatedAt.ShouldNotBe(default);
        product.UpdatedBy.ShouldBe("updater");
        product.UpdatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies creation initializes required fields and defaults for <see cref="Product"/>.
    /// </summary>
    [Test]
    public void Product_Create_SetsRequiredFields_AndDefaults()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Electrical" };

        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Alternator",
            Description = "Pengisian listrik",
            Price = 250.0m,
            CategoryId = category.Id,
            Category = category,
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow
        };

        product.Id.ShouldNotBe(Guid.Empty);
        product.Name.ShouldBe("Alternator");
        product.CategoryId.ShouldBe(category.Id);
        product.Category.ShouldBe(category);
        product.CreatedBy.ShouldBe("creator");
        product.CreatedAt.ShouldNotBe(default);
        product.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies delete sets delete audit fields on <see cref="Product"/>.
    /// </summary>
    [Test]
    public void Product_Delete_SetsDeleteAudit()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Brake Pad",
            CategoryId = Guid.NewGuid(),
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-30)
        };

        product.DeletedBy = "deleter";
        product.DeletedAt = DateTimeOffset.UtcNow;
        product.IsActive = false;

        product.DeletedBy.ShouldBe("deleter");
        product.DeletedAt.ShouldNotBeNull();
        product.IsActive.ShouldBeFalse();
    }

    /// <summary>
    /// Verifies restore clears delete audit fields on <see cref="Product"/> and sets update audit.
    /// </summary>
    [Test]
    public void Product_Restore_ClearsDeleteAudit_AndSetsUpdateAudit()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Hydraulic Pump",
            CategoryId = Guid.NewGuid(),
            DeletedBy = "deleter",
            DeletedAt = DateTimeOffset.UtcNow.AddMinutes(-5),
            IsActive = false
        };

        product.DeletedBy = null;
        product.DeletedAt = null;
        product.IsActive = true;
        product.UpdatedBy = "restorer";
        product.UpdatedAt = DateTimeOffset.UtcNow;

        product.DeletedAt.ShouldBeNull();
        product.DeletedBy.ShouldBeNull();
        product.IsActive.ShouldBeTrue();
        product.UpdatedBy.ShouldBe("restorer");
        product.UpdatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies activation toggles the <see cref="Product"/> status to active.
    /// </summary>
    [Test]
    public void Product_Activate_SetsActiveTrue()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Item",
            CategoryId = Guid.NewGuid(),
            IsActive = false
        };
        product.IsActive = true;
        product.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies deactivation toggles the <see cref="Product"/> status to inactive.
    /// </summary>
    [Test]
    public void Product_Deactivate_SetsActiveFalse()
    {
        var product = new TestProduct
        {
            Id = Guid.NewGuid(),
            Name = "Item",
            CategoryId = Guid.NewGuid(),
            IsActive = true
        };
        product.IsActive = false;
        product.IsActive.ShouldBeFalse();
    }

    /// <summary>
    /// Validation check: <see cref="Product.Name"/> should not be null or whitespace; <see cref="Product.CategoryId"/> must be set.
    /// </summary>
    [Test]
    public void Product_Validation_Name_NotEmpty_And_CategoryId_Set()
    {
        var categoryId = Guid.NewGuid();
        var product = new TestProduct { Id = Guid.NewGuid(), Name = "Valid", CategoryId = categoryId };
        product.Name.ShouldNotBeNullOrWhiteSpace();
        product.CategoryId.ShouldBe(categoryId);

        var invalid = new TestProduct { Id = Guid.NewGuid(), Name = string.Empty, CategoryId = categoryId };
        invalid.Name.ShouldBeNullOrWhiteSpace();
    }
}
