// -----------------------------------------------------------------------------------
// Filename: ValueObjects.CommonTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Tests.ValueObjects;

/// <summary>
/// Common tests for value objects like <see cref="Description"/>, <see cref="ActorName"/>,
/// </summary>
public class ValueObjectsCommonTests
{
    /// <summary>
    /// Verifies that <see cref="Description"/> allows null, trims whitespace,
    /// </summary>
    [Test]
    public void Description_AllowsNull_TrimsAndLimits()
    {
        var d1 = new Description(null);
        d1.Value.ShouldBeNull();

        var d2 = new Description("  hello  ");
        d2.Value.ShouldBe("hello");

        Should.Throw<ArgumentException>(() => new Description(new string('a', 1001)));
    }

    /// <summary>
    /// Verifies that <see cref="ActorName"/> allows null, trims whitespace,
    /// </summary>
    [Test]
    public void ActorName_AllowsNull_ValidatesLength_AndNotEmptyWhenProvided()
    {
        var a1 = new ActorName(null);
        a1.Value.ShouldBeNull();

        var a2 = new ActorName("  john  ");
        a2.Value.ShouldBe("john");

        Should.Throw<ArgumentException>(() => new ActorName("   "));
        Should.Throw<ArgumentException>(() => new ActorName(new string('a', 201)));
    }

    /// <summary>
    /// Verifies that <see cref="AuditTime"/> allows null and stores the provided value.
    /// </summary>
    [Test]
    public void AuditTime_AllowsNull_StoresValue()
    {
        var t1 = new AuditTime(null);
        t1.Value.ShouldBeNull();

        var now = DateTimeOffset.UtcNow;
        var t2 = new AuditTime(now);
        t2.Value.ShouldBe(now);
    }

    /// <summary>
    /// Verifies that <see cref="ActiveStatus"/> correctly stores boolean values.
    /// </summary>
    [Test]
    public void ActiveStatus_StoresBoolean()
    {
        new ActiveStatus(true).Value.ShouldBeTrue();
        new ActiveStatus(false).Value.ShouldBeFalse();
    }
}
