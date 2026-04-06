// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.ValueObjects;

/// <summary>
/// Value object representing a Product ID.
/// </summary>
public readonly record struct ProductId
{
    /// <summary>
    /// Gets the underlying GUID value of the Product ID.
    /// </summary>
    public Guid Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductId"/> struct.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException">ArgumentException</exception>
    public ProductId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("ProductId must not be empty.");
        }

        Value = value;
    }

    /// <summary>
    /// Returns the string representation of the Product ID.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value.ToString();

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public static implicit operator Guid(ProductId id) => id.Value;

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator ProductId(Guid value) => new(value);
}

/// <summary>
/// Value object representing a Product Name.
/// </summary>
public readonly record struct ProductName
{
    /// <summary>
    /// Gets the underlying string value of the Product Name.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductName"/> struct.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException">ArgumentException</exception>
    public ProductName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("ProductName must not be empty.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > 200)
        {
            throw new ArgumentException("ProductName must be at most 200 characters.");
        }

        Value = trimmed;
    }

    /// <summary>
    /// Returns the string representation of the Product Name.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value;

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public static implicit operator string(ProductName name) => name.Value;

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator ProductName(string value) => new(value);
}

/// <summary>
/// Value object representing a Price.
/// </summary>
public readonly record struct Price
{
    /// <summary>
    /// Gets the underlying decimal value of the Price.
    /// </summary>
    public decimal Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Price"/> struct.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException">ArgumentException</exception>
    public Price(decimal value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Price must be non-negative.");
        }

        Value = decimal.Round(value, 2, MidpointRounding.ToEven);
    }

    /// <summary>
    /// Returns the string representation of the Price.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="price"></param>
    /// <returns></returns>
    public static implicit operator decimal(Price price) => price.Value;

    /// <summary>
    /// Implicit conversion operators for easy usage.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static implicit operator Price(decimal value) => new(value);
}
