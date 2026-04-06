// -----------------------------------------------------------------------------------
// Filename: BaseAuditableEntityTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Tests.Domain;

/// <summary>
/// BaseAuditableEntityTests
/// </summary>
public class BaseAuditableEntityTests
{
    private sealed record TestAuditableEntity : BaseAuditableEntity<Guid>
    {
        public required string Name { get; init; }
    }

    /// <summary>
    /// Defaults_Should_Be_Set_Correctly
    /// </summary>
    [Test]
    public void Defaults_Should_Be_Set_Correctly()
    {
        var entity = new TestAuditableEntity { Id = Guid.NewGuid(), Name = "X" };

        entity.IsActive.ShouldBeTrue();
        entity.CreatedBy.ShouldBeNull();
        entity.CreatedAt.ShouldBeNull();
        entity.UpdatedBy.ShouldBeNull();
        entity.UpdatedAt.ShouldBeNull();
        entity.DeletedBy.ShouldBeNull();
        entity.DeletedAt.ShouldBeNull();
    }

    /// <summary>
    /// Properties_Should_Be_Assignable
    /// </summary>
    [Test]
    public void Properties_Should_Be_Assignable()
    {
        var now = DateTimeOffset.UtcNow;
        var entity = new TestAuditableEntity
        {
            Id = Guid.NewGuid(),
            Name = "X",
            CreatedBy = "user",
            CreatedAt = now,
            UpdatedBy = "user2",
            UpdatedAt = now.AddMinutes(1),
            DeletedBy = "user3",
            DeletedAt = now.AddMinutes(2),
            IsActive = false
        };

        entity.CreatedBy.ShouldBe("user");
        entity.CreatedAt.ShouldBe(now);
        entity.UpdatedBy.ShouldBe("user2");
        entity.UpdatedAt.ShouldBe(now.AddMinutes(1));
        entity.DeletedBy.ShouldBe("user3");
        entity.DeletedAt.ShouldBe(now.AddMinutes(2));
        entity.IsActive.ShouldBeFalse();
    }
}
