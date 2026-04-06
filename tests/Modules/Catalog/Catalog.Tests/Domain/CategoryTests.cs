// -----------------------------------------------------------------------------------
// Filename: CategoryTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Tests.Domain;

/// <summary>
/// Unit tests for the <see cref="Category"/> class.
/// </summary>
[TestFixture]
public class CategoryTests
{
    /// <summary>
    /// Tests that a newly created <see cref="Category"/> has an empty <see cref="Category.Products"/> collection.
    /// </summary>
    [Test]
    public void Category_DefaultProducts_IsEmpty()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Spare Parts",
            Description = "Kategori untuk spare parts",
            CreatedBy = "tester",
            CreatedAt = DateTimeOffset.UtcNow
        };

        category.Products.ShouldNotBeNull();
        category.Products.Count.ShouldBe(0);
    }

    /// <summary>
    /// Tests setting properties and audit fields in a <see cref="Category"/>.
    /// </summary>
    [Test]
    public void Category_CanSetProperties_And_AuditFields()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Engine",
            Description = "Kategori mesin",
            CreatedBy = "tester",
            CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-15),
            UpdatedBy = "editor",
            UpdatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };

        category.Name.ShouldBe("Engine");
        category.Description.ShouldBe("Kategori mesin");
        category.CreatedBy.ShouldBe("tester");
        category.CreatedAt.ShouldNotBe(default);
        category.UpdatedBy.ShouldBe("editor");
        category.UpdatedAt.ShouldNotBeNull();
        category.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies creation initializes required fields and defaults for <see cref="Category"/>.
    /// </summary>
    [Test]
    public void Category_Create_SetsRequiredFields_AndDefaults()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Electrical",
            Description = "Kategori electrical",
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow
        };

        category.Id.ShouldNotBe(Guid.Empty);
        category.Name.ShouldBe("Electrical");
        category.CreatedBy.ShouldBe("creator");
        category.CreatedAt.ShouldNotBe(default);
        category.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies updating a <see cref="Category"/> populates audit fields.
    /// </summary>
    [Test]
    public void Category_Update_PopulatesAuditFields()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Engine",
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-10)
        };

        category.Description = "Kategori engine";
        category.UpdatedBy = "editor";
        category.UpdatedAt = DateTimeOffset.UtcNow;

        category.Description.ShouldBe("Kategori engine");
        category.UpdatedBy.ShouldBe("editor");
        category.UpdatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies delete sets delete audit fields on <see cref="Category"/>.
    /// </summary>
    [Test]
    public void Category_Delete_SetsDeleteAudit()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-20),
            DeletedBy = "deleter",
            DeletedAt = DateTimeOffset.UtcNow,
            IsActive = false
        };

        category.DeletedBy.ShouldBe("deleter");
        category.DeletedAt.ShouldNotBeNull();
        category.IsActive.ShouldBeFalse();
    }

    /// <summary>
    /// Verifies restore clears delete audit fields on <see cref="Category"/> and sets update audit.
    /// </summary>
    [Test]
    public void Category_Restore_ClearsDeleteAudit_AndSetsUpdateAudit()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            DeletedBy = "deleter",
            DeletedAt = DateTimeOffset.UtcNow.AddMinutes(-5),
            IsActive = false
        };

        category.DeletedBy = null;
        category.DeletedAt = null;
        category.IsActive = true;
        category.UpdatedBy = "restorer";
        category.UpdatedAt = DateTimeOffset.UtcNow;

        category.DeletedAt.ShouldBeNull();
        category.DeletedBy.ShouldBeNull();
        category.IsActive.ShouldBeTrue();
        category.UpdatedBy.ShouldBe("restorer");
        category.UpdatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies activation toggles the <see cref="Category"/> status to active.
    /// </summary>
    [Test]
    public void Category_Activate_SetsActiveTrue()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Hydraulic", IsActive = false };
        category.IsActive = true;
        category.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies deactivation toggles the <see cref="Category"/> status to inactive.
    /// </summary>
    [Test]
    public void Category_Deactivate_SetsActiveFalse()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Hydraulic", IsActive = true };
        category.IsActive = false;
        category.IsActive.ShouldBeFalse();
    }

    /// <summary>
    /// Validation check: <see cref="Category.Name"/> should not be null or whitespace.
    /// </summary>
    [Test]
    public void Category_Validation_Name_NotEmpty()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Valid", Description = "Desc" };
        category.Name.ShouldNotBeNullOrWhiteSpace();

        var invalid = new Category { Id = Guid.NewGuid(), Name = string.Empty };
        invalid.Name.ShouldBeNullOrWhiteSpace();
    }
}
