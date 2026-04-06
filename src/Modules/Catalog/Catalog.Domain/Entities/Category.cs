// -----------------------------------------------------------------------------------
// Filename: Category.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Domain.Events;
using NetCa.Modules.Catalog.Domain.ValueObjects;

namespace NetCa.Modules.Catalog.Domain.Entities;

/// <summary>
/// Category aggregate root entity with rich domain behavior.
/// </summary>
public record Category : BaseAuditableEntity<Guid>
{
    /// <summary>
    /// Gets or sets the name of the category.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the description of the category.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the collection of products associated with the category.
    /// </summary>
    public ICollection<Product> Products { get; set; } = [];

    /// <summary>
    /// Factory method to create a new category with domain events.
    /// </summary>
    /// <param name="name">The category name.</param>
    /// <param name="description">The category description.</param>
    /// <param name="createdBy">The user creating the category.</param>
    /// <returns>A new category instance.</returns>
    public static Category Create(CategoryName name, string? description = null, string? createdBy = null)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = name.Value,
            Description = description?.Trim(),
            IsActive = true,
            CreatedBy = createdBy,
            CreatedAt = DateTimeOffset.UtcNow
        };

        category.AddDomainEvent(new CategoryCreatedEvent(category));

        return category;
    }

    /// <summary>
    /// Updates the category name using value object validation.
    /// </summary>
    /// <param name="name">The new category name.</param>
    /// <param name="updatedBy">The user updating the category.</param>
    public void UpdateName(CategoryName name, string? updatedBy = null)
    {
        if (IsDeleted)
        {
            throw new DomainException("Cannot update a deleted category.");
        }

        if (Name == name.Value)
        {
            return; // No change needed
        }

        Name = name.Value;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new CategoryUpdatedEvent(this));
    }

    /// <summary>
    /// Updates the category description.
    /// </summary>
    /// <param name="description">The new description.</param>
    /// <param name="updatedBy">The user updating the category.</param>
    public void UpdateDescription(string? description, string? updatedBy = null)
    {
        if (IsDeleted)
        {
            throw new DomainException("Cannot update a deleted category.");
        }

        var trimmed = description?.Trim();

        if (Description == trimmed)
        {
            return; // No change needed
        }

        Description = trimmed;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new CategoryUpdatedEvent(this));
    }

    /// <summary>
    /// Soft-deletes the category.
    /// </summary>
    /// <param name="deletedBy">The user deleting the category.</param>
    public override void SoftDelete(string? deletedBy = null)
    {
        base.SoftDelete(deletedBy);
        AddDomainEvent(new CategoryDeletedEvent(this));
    }

    /// <summary>
    /// Restores a soft-deleted category.
    /// </summary>
    public override void Restore()
    {
        base.Restore();
        AddDomainEvent(new CategoryRestoredEvent(this));
    }

    /// <summary>
    /// Activates the category.
    /// </summary>
    public override void Activate()
    {
        base.Activate();
        AddDomainEvent(new CategoryActivatedEvent(this));
    }

    /// <summary>
    /// Deactivates the category.
    /// </summary>
    public override void Deactivate()
    {
        base.Deactivate();
        AddDomainEvent(new CategoryDeactivatedEvent(this));
    }
}
