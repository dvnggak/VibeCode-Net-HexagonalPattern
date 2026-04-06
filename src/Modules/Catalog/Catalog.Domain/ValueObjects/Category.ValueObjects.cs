// -----------------------------------------------------------------------------------
// Filename: Category.ValueObjects.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.ValueObjects;

/// <summary>
/// Value object representing a Category ID.
/// </summary>
public readonly record struct CategoryId
{
    /// <summary>
    /// Gets the underlying GUID value of the Category ID.
    /// </summary>
    public Guid Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryId"/> struct.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException">ArgumentException</exception>
    public CategoryId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("CategoryId must not be empty.");
        }

        Value = value;
    }

    /// <summary>
    /// Returns the string representation of the Category ID.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value.ToString();

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public static implicit operator Guid(CategoryId id) => id.Value;

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator CategoryId(Guid value) => new(value);
}

/// <summary>
/// Value object representing a Category Name.
/// </summary>
public readonly record struct CategoryName
{
    /// <summary>
    /// Gets the underlying string value of the Category Name.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryName"/> struct.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException">ArgumentException</exception>
    public CategoryName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("CategoryName must not be empty.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > 200)
        {
            throw new ArgumentException("CategoryName must be at most 200 characters.");
        }

        Value = trimmed;
    }

    /// <summary>
    /// Returns the string representation of the Category Name.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value;

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public static implicit operator string(CategoryName name) => name.Value;

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator CategoryName(string value) => new(value);
}
