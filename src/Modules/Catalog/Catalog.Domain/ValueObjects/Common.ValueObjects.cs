// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.ValueObjects;

/// <summary>
/// A brief description or summary, limited to 1000 characters.
/// </summary>
public readonly record struct Description
{
    /// <summary>
    /// Gets the description text, trimmed and validated.
    /// </summary>
    public string? Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Description"/> struct.
    /// Creates a new <see cref="Description"/> instance.
    /// Trims whitespace and ensures the length does not exceed 1000 characters.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException">ArgumentException</exception>
    public Description(string? value)
    {
        var trimmed = value?.Trim();
        if (trimmed is not null && trimmed.Length > 1000)
        {
            throw new ArgumentException("Description must be at most 1000 characters.");
        }

        Value = trimmed;
    }

    /// <summary>
    /// Returns the description text or an empty string if null.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value ?? string.Empty;

    /// <summary>
    /// Implicitly converts between <see cref="Description"/> and <see cref="string"/>.
    /// </summary>
    /// <param name="description"></param>
    /// <returns></returns>
    public static implicit operator string?(Description description) => description.Value;

    /// <summary>
    /// Implicitly converts between <see cref="string"/> and <see cref="Description"/>.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator Description(string? value) => new(value);
}

/// <summary>
/// The name of an actor (user or system) performing an action, limited to 200 characters.
/// </summary>
public readonly record struct ActorName
{
    /// <summary>
    /// Gets the actor name, trimmed and validated.
    /// </summary>
    public string? Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ActorName"/> struct.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException">ArgumentException</exception>
    public ActorName(string? value)
    {
        var trimmed = value?.Trim();
        if (trimmed is not null)
        {
            switch (trimmed.Length)
            {
                case 0:
                    throw new ArgumentException("ActorName must not be empty when provided.");
                case > 200:
                    throw new ArgumentException("ActorName must be at most 200 characters.");
            }
        }

        Value = trimmed;
    }

    /// <summary>
    /// Returns the actor name or an empty string if null.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value ?? string.Empty;

    /// <summary>
    /// Implicitly converts between <see cref="ActorName"/> and <see cref="string"/>.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public static implicit operator string?(ActorName name) => name.Value;

    /// <summary>
    /// Implicitly converts between <see cref="string"/> and <see cref="ActorName"/>.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator ActorName(string? value) => new(value);
}

/// <summary>
/// A timestamp representing when an audit event occurred.
/// </summary>
public readonly record struct AuditTime
{
    /// <summary>
    /// Gets the audit timestamp value.
    /// </summary>
    public DateTimeOffset? Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditTime"/> struct.
    /// </summary>
    /// <param name="value"></param>
    public AuditTime(DateTimeOffset? value)
    {
        Value = value;
    }

    /// <summary>
    /// Returns the audit timestamp in ISO 8601 format or an empty string if null.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value?.ToString("O") ?? string.Empty;

    /// <summary>
    /// Implicitly converts between <see cref="AuditTime"/> and <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="time"></param>
    /// <returns></returns>
    public static implicit operator DateTimeOffset?(AuditTime time) => time.Value;

    /// <summary>
    /// Implicitly converts between <see cref="DateTimeOffset"/> and <see cref="AuditTime"/>.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator AuditTime(DateTimeOffset? value) => new(value);
}

/// <summary>
/// Indicates whether an entity is active or inactive.
/// </summary>
public readonly record struct ActiveStatus
{
    /// <summary>
    /// Gets a value indicating whether gets the active status value.
    /// </summary>
    public bool Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ActiveStatus"/> struct.
    /// </summary>
    /// <param name="value"></param>
    public ActiveStatus(bool value)
    {
        Value = value;
    }

    /// <summary>
    /// Returns the string representation of the active status ("True" or "False").
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value.ToString();

    /// <summary>
    /// Implicitly converts between <see cref="ActiveStatus"/> and <see cref="bool"/>.
    /// </summary>
    /// <param name="status"></param>
    /// <returns></returns>
    public static implicit operator bool(ActiveStatus status) => status.Value;

    /// <summary>
    /// Implicitly converts between <see cref="bool"/> and <see cref="ActiveStatus"/>.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator ActiveStatus(bool value) => new(value);
}
