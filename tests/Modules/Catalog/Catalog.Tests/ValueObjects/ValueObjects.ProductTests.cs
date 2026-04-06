// -----------------------------------------------------------------------------------
// Filename: ValueObjects.ProductTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Tests.ValueObjects;

/// <summary>
/// Tests for product-related value objects like <see cref="ProductId"/>, <see cref="ProductName"/>, <see cref="Price"/>.
/// </summary>
public class ValueObjectsProductTests
{
    /// <summary>
    /// Verifies that <see cref="ProductId"/> does not allow empty GUID.
    /// </summary>
    [Test]
    public void ProductId_Empty_Throws()
    {
        Should.Throw<ArgumentException>(() => new ProductId(Guid.Empty));
    }

    /// <summary>
    /// Verifies that <see cref="ProductName"/> trims whitespace, enforces length limits,
    /// </summary>
    [Test]
    public void ProductName_Invalid_Throws()
    {
        Should.Throw<ArgumentException>(() => new ProductName("   "));
        Should.Throw<ArgumentException>(() => new ProductName(new string('a', 201)));
    }

    /// <summary>
    /// Verifies that <see cref="Price"/> does not allow negative values and rounds to two decimal places using MidpointRounding.ToEven.
    /// </summary>
    [Test]
    public void Price_Negative_Throws()
    {
        Should.Throw<ArgumentException>(() => new Price(-1m));
    }

    /// <summary>
    /// Verifies that <see cref="Price"/> rounds to two decimal places using MidpointRounding.ToEven.
    /// </summary>
    [Test]
    public void Price_Rounds_ToTwoDecimals_MidpointEven()
    {
        var p1 = new Price(10.125m); // 12 is even -> 10.12
        p1.Value.ShouldBe(10.12m);

        var p2 = new Price(10.135m); // 14 is even -> 10.14
        p2.Value.ShouldBe(10.14m);
    }
}
