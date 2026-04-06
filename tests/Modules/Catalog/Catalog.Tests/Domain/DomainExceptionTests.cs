// -----------------------------------------------------------------------------------
// Filename: DomainExceptionTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Domain;

namespace NetCa.Modules.Catalog.Tests.Domain;

/// <summary>
/// Tests for the DomainException behavior.
/// </summary>
public class DomainExceptionTests
{
    /// <summary>
    /// DomainException should be a subclass of Exception.
    /// </summary>
    [Test]
    public void DomainException_Is_Exception_Type()
    {
        typeof(DomainException).IsSubclassOf(typeof(Exception)).ShouldBeTrue();
    }

    /// <summary>
    /// DomainException should inherit from Base.Domain.Common.DomainException.
    /// </summary>
    [Test]
    public void DomainException_Inherits_From_Base_DomainException()
    {
        typeof(DomainException).IsSubclassOf(typeof(Base.Domain.Common.DomainException)).ShouldBeTrue();
    }

    /// <summary>
    /// DomainException should be constructible with a message.
    /// </summary>
    [Test]
    public void Can_Construct_DomainException_With_Message()
    {
        // Act
        var ex = new DomainException("Business error");

        // Assert
        ex.Message.ShouldBe("Business error");
    }
}
