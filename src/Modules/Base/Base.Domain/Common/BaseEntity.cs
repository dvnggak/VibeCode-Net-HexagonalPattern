// -----------------------------------------------------------------------------------
// Filename: BaseEntity.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.ComponentModel.DataAnnotations.Schema;

namespace NetCa.Modules.Base.Domain.Common;

/// <summary>
/// Base class for entities with domain event support.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract record BaseEntity<T>
{
    /// <summary>
    /// Gets or sets unique identifier for the entity.
    /// </summary>
    public required T Id { get; set; }

    private readonly List<BaseEvent> _domainEvents = [];

    /// <summary>
    /// Gets collection of domain events associated with the entity.
    /// </summary>
    [NotMapped]
    public IReadOnlyCollection<BaseEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Adds a domain event to the entity's event collection.
    /// </summary>
    /// <param name="domainEvent"></param>
    public void AddDomainEvent(BaseEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Removes a domain event from the entity's event collection.
    /// </summary>
    /// <param name="domainEvent"></param>
    public void RemoveDomainEvent(BaseEvent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    /// <summary>
    /// Clears all domain events from the entity's event collection.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
