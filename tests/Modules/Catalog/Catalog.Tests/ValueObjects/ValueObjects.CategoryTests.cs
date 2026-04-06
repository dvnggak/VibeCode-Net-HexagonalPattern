// -----------------------------------------------------------------------------------
// Filename: ValueObjects.CategoryTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Tests.ValueObjects;

/// <summary>
/// Tests for category value objects.
/// </summary>
public class ValueObjectsCategoryTests
{
    /// <summary>
    /// Tests that creating a CategoryId with an empty GUID throws an ArgumentException.
    /// </summary>
    [Test]
    public void CategoryId_Empty_Throws()
    {
        Should.Throw<ArgumentException>(() => new CategoryId(Guid.Empty));
    }

    /// <summary>
    /// Tests that creating a CategoryName with invalid values throws an ArgumentException.
    /// </summary>
    [Test]
    public void CategoryName_Invalid_Throws()
    {
        Should.Throw<ArgumentException>(() => new CategoryName("   "));
        Should.Throw<ArgumentException>(() => new CategoryName(new string('a', 201)));
    }
}
