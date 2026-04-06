// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Domain.Events;
using NetCa.Modules.Catalog.Domain.ValueObjects;

namespace NetCa.Modules.Catalog.Domain.Entities;

/// <summary>
/// Product aggregate root entity with rich domain behavior.
/// </summary>
public record Product : BaseAuditableEntity<Guid>
{
    /// <summary>
    /// Gets or sets the name of the product.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the description of the product.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the price of the product.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the associated category.
    /// </summary>
    public required Guid CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the associated category.
    /// </summary>
    public Category? Category { get; set; }

    /// <summary>
    /// Factory method to create a new product with domain events.
    /// </summary>
    /// <param name="name">The product name.</param>
    /// <param name="price">The product price.</param>
    /// <param name="categoryId">The category identifier.</param>
    /// <param name="description">The product description.</param>
    /// <param name="createdBy">The user creating the product.</param>
    /// <returns>A new product instance.</returns>
    public static Product Create(
        ProductName name,
        Price price,
        CategoryId categoryId,
        string? description = null,
        string? createdBy = null)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Value,
            Price = price.Value,
            CategoryId = categoryId.Value,
            Description = description?.Trim(),
            IsActive = true,
            CreatedBy = createdBy,
            CreatedAt = DateTimeOffset.UtcNow
        };

        product.AddDomainEvent(new ProductCreatedEvent(product));

        return product;
    }

    /// <summary>
    /// Factory method to reconstitute a product from persistence.
    /// </summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="name">The product name.</param>
    /// <param name="price">The product price.</param>
    /// <param name="categoryId">The category identifier.</param>
    /// <param name="description">The product description.</param>
    /// <returns>A product instance.</returns>
    public static Product Reconstitute(
        Guid id,
        string name,
        decimal price,
        Guid categoryId,
        string? description)
    {
        return new Product
        {
            Id = id,
            Name = name,
            Price = price,
            CategoryId = categoryId,
            Description = description
        };
    }

    /// <summary>
    /// Updates the product name using value object validation.
    /// </summary>
    /// <param name="name">The new product name.</param>
    /// <param name="updatedBy">The user updating the product.</param>
    public void UpdateName(ProductName name, string? updatedBy = null)
    {
        if (IsDeleted)
        {
            throw new DomainException("Cannot update a deleted product.");
        }

        if (Name == name.Value)
        {
            return;
        }

        Name = name.Value;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new ProductUpdatedEvent(this));
    }

    /// <summary>
    /// Updates the product price using value object validation.
    /// </summary>
    /// <param name="price">The new price.</param>
    /// <param name="updatedBy">The user updating the product.</param>
    public void UpdatePrice(Price price, string? updatedBy = null)
    {
        if (IsDeleted)
        {
            throw new DomainException("Cannot update a deleted product.");
        }

        if (Price == price.Value)
        {
            return;
        }

        Price = price.Value;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new ProductUpdatedEvent(this));
    }

    /// <summary>
    /// Updates the product description.
    /// </summary>
    /// <param name="description">The new description.</param>
    /// <param name="updatedBy">The user updating the product.</param>
    public void UpdateDescription(string? description, string? updatedBy = null)
    {
        if (IsDeleted)
        {
            throw new DomainException("Cannot update a deleted product.");
        }

        var trimmed = description?.Trim();

        if (Description == trimmed)
        {
            return;
        }

        Description = trimmed;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new ProductUpdatedEvent(this));
    }

    /// <summary>
    /// Changes the product's category using value object validation.
    /// </summary>
    /// <param name="categoryId">The new category identifier.</param>
    /// <param name="updatedBy">The user updating the product.</param>
    public void ChangeCategory(CategoryId categoryId, string? updatedBy = null)
    {
        if (IsDeleted)
        {
            throw new DomainException("Cannot update a deleted product.");
        }

        if (CategoryId == categoryId.Value)
        {
            return;
        }

        CategoryId = categoryId.Value;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new ProductUpdatedEvent(this));
    }

    /// <summary>
    /// Soft-deletes the product.
    /// </summary>
    /// <param name="deletedBy">The user deleting the product.</param>
    public override void SoftDelete(string? deletedBy = null)
    {
        base.SoftDelete(deletedBy);
        AddDomainEvent(new ProductDeletedEvent(this));
    }

    /// <summary>
    /// Restores a soft-deleted product.
    /// </summary>
    public override void Restore()
    {
        base.Restore();
        AddDomainEvent(new ProductRestoredEvent(this));
    }

    /// <summary>
    /// Activates the product.
    /// </summary>
    public override void Activate()
    {
        base.Activate();
        AddDomainEvent(new ProductActivatedEvent(this));
    }

    /// <summary>
    /// Deactivates the product.
    /// </summary>
    public override void Deactivate()
    {
        base.Deactivate();
        AddDomainEvent(new ProductDeactivatedEvent(this));
    }
}
