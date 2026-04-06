// -----------------------------------------------------------------------------------
// Filename: CategoryEventsTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Tests.Domain;

/// <summary>
/// Tests for Category events ensuring all fields are included.
/// </summary>
[TestFixture]
public class CategoryEventsTests
{
    /// <summary>
    /// Verifies adding, removing, and clearing <see cref="Category"/> domain events.
    /// </summary>
    [Test]
    public void Category_DomainEvents_Add_Remove_Clear_Work()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Engine",
            Description = "Kategori mesin",
            CreatedBy = "tester",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryCreatedEvent(category);

        // Add
        category.AddDomainEvent(evt);
        category.DomainEvents.Count.ShouldBe(1);
        category.DomainEvents.ShouldContain(evt);

        // Remove
        category.RemoveDomainEvent(evt);
        category.DomainEvents.Count.ShouldBe(0);

        // Add again then clear
        category.AddDomainEvent(evt);
        category.DomainEvents.Count.ShouldBe(1);
        category.ClearDomainEvents();
        category.DomainEvents.Count.ShouldBe(0);
    }

    /// <summary>
    /// Verifies that <see cref="CategoryCreatedEvent"/> carries the created <see cref="Category"/>
    /// and all relevant fields are populated.
    /// </summary>
    [Test]
    public void CategoryCreatedEvent_HoldsCategory_AllFieldsFilled()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            Description = "Kategori filter",
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedBy = null,
            UpdatedAt = null,
            DeletedBy = null,
            DeletedAt = null,
            IsActive = true
        };

        var evt = new CategoryCreatedEvent(category);
        evt.Item.ShouldBe(category);
        category.Id.ShouldNotBe(Guid.Empty);
        category.Name.ShouldBe("Filters");
        category.Description.ShouldBe("Kategori filter");
        category.CreatedBy.ShouldBe("creator");
        category.CreatedAt.ShouldNotBe(default);
        category.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that <see cref="CategoryUpdatedEvent"/> carries the updated <see cref="Category"/>
    /// and audit fields are populated.
    /// </summary>
    [Test]
    public void CategoryUpdatedEvent_HoldsCategory_AllFieldsFilled()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Hydraulic",
            Description = "Kategori hydraulic",
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-10),
            UpdatedBy = "updater",
            UpdatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };

        var evt = new CategoryUpdatedEvent(category);
        evt.Item.ShouldBe(category);
        category.UpdatedBy.ShouldBe("updater");
        category.UpdatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="CategoryActivatedEvent"/> carries the <see cref="Category"/> with active status.
    /// </summary>
    [Test]
    public void CategoryActivatedEvent_HoldsCategory_AllFieldsFilled()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Electrical",
            Description = "Kategori electrical",
            IsActive = true,
            CreatedBy = "creator",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryActivatedEvent(category);
        evt.Item.ShouldBe(category);
        category.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies that <see cref="CategoryDeactivatedEvent"/> carries the <see cref="Category"/> with inactive status.
    /// </summary>
    [Test]
    public void CategoryDeactivatedEvent_HoldsCategory_AllFieldsFilled()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Engine",
            Description = "Kategori engine",
            IsActive = false,
            UpdatedBy = "operator",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryDeactivatedEvent(category);
        evt.Item.ShouldBe(category);
        category.IsActive.ShouldBeFalse();
        category.UpdatedBy.ShouldBe("operator");
    }

    /// <summary>
    /// Verifies that <see cref="CategoryDeletedEvent"/> carries the deleted <see cref="Category"/>
    /// and delete audit fields are populated.
    /// </summary>
    [Test]
    public void CategoryDeletedEvent_HoldsCategory_AllFieldsFilled()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            Description = "Kategori filter",
            DeletedBy = "deleter",
            DeletedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryDeletedEvent(category);
        evt.Item.ShouldBe(category);
        category.DeletedBy.ShouldBe("deleter");
        category.DeletedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="CategoryRestoredEvent"/> carries the restored <see cref="Category"/>
    /// and delete audit fields are cleared.
    /// </summary>
    [Test]
    public void CategoryRestoredEvent_HoldsCategory_AllFieldsFilled()
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Filters",
            Description = "Kategori filter",
            DeletedBy = null,
            DeletedAt = null,
            UpdatedBy = "restorer",
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var evt = new CategoryRestoredEvent(category);
        evt.Item.ShouldBe(category);
        category.DeletedAt.ShouldBeNull();
        category.DeletedBy.ShouldBeNull();
        category.UpdatedBy.ShouldBe("restorer");
    }
}
