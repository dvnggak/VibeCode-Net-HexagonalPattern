// -----------------------------------------------------------------------------------
// Filename: BaseAuditableEntity.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Domain.Common;

/// <summary>
/// Base class for auditable entities with rich domain behavior.
/// </summary>
/// <typeparam name="T">The type of the entity's identifier.</typeparam>
public abstract record BaseAuditableEntity<T> : BaseEntity<T>
{
    /// <summary>
    /// Gets or sets the user who created the entity.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the entity was created.
    /// </summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the user who last updated the entity.
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the entity was last updated.
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the user who deleted the entity.
    /// </summary>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the entity was deleted.
    /// </summary>
    public DateTimeOffset? DeletedAt { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the entity is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets a value indicating whether the entity has been soft-deleted.
    /// </summary>
    public bool IsDeleted => DeletedAt.HasValue;

    /// <summary>
    /// Marks the entity as created with the specified user and timestamp.
    /// </summary>
    /// <param name="createdBy">The user who created the entity.</param>
    protected void MarkCreated(string? createdBy = null)
    {
        CreatedBy = createdBy;
        CreatedAt = DateTimeOffset.UtcNow;
        IsActive = true;
    }

    /// <summary>
    /// Marks the entity as updated with the specified user and timestamp.
    /// </summary>
    /// <param name="updatedBy">The user who updated the entity.</param>
    protected void MarkUpdated(string? updatedBy = null)
    {
        UpdatedBy = updatedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Soft-deletes the entity.
    /// </summary>
    /// <param name="deletedBy">The user who deleted the entity.</param>
    /// <exception cref="DomainException">Thrown when the entity is already deleted.</exception>
    public virtual void SoftDelete(string? deletedBy = null)
    {
        if (IsDeleted)
        {
            throw new DomainException("Entity is already deleted.");
        }

        DeletedBy = deletedBy;
        DeletedAt = DateTimeOffset.UtcNow;
        IsActive = false;
    }

    /// <summary>
    /// Restores a soft-deleted entity.
    /// </summary>
    /// <exception cref="DomainException">Thrown when the entity is not deleted.</exception>
    public virtual void Restore()
    {
        if (!IsDeleted)
        {
            throw new DomainException("Entity is not deleted.");
        }

        DeletedBy = null;
        DeletedAt = null;
        IsActive = true;
    }

    /// <summary>
    /// Activates the entity.
    /// </summary>
    /// <exception cref="DomainException">Thrown when the entity is already active or deleted.</exception>
    public virtual void Activate()
    {
        if (IsDeleted)
        {
            throw new DomainException("Cannot activate a deleted entity.");
        }

        if (IsActive)
        {
            throw new DomainException("Entity is already active.");
        }

        IsActive = true;
    }

    /// <summary>
    /// Deactivates the entity.
    /// </summary>
    /// <exception cref="DomainException">Thrown when the entity is already inactive or deleted.</exception>
    public virtual void Deactivate()
    {
        if (IsDeleted)
        {
            throw new DomainException("Cannot deactivate a deleted entity.");
        }

        if (!IsActive)
        {
            throw new DomainException("Entity is already inactive.");
        }

        IsActive = false;
    }
}
