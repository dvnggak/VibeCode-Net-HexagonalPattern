// -----------------------------------------------------------------------------------
// Filename: CategoryRepositoryTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Domain.Common.Models;
using NetCa.Modules.Catalog.Domain.Entities;
using NetCa.Modules.Catalog.Infrastructure.Repositories;
using NUnit.Framework;
using Shouldly;

namespace NetCa.Modules.Catalog.Infrastructure.Tests.Repositories;

/// <summary>
/// CategoryRepositoryTests
/// </summary>
public sealed class CategoryRepositoryTests : RepositoryTestBase
{
    /// <summary>
    /// Create_And_GetById_Works
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Create_And_GetById_Works()
    {
        var ctx = CreateContext();
        var repo = new EfCategoryRepository(ctx);

        var category = new Category { Id = Guid.NewGuid(), Name = "Tools", Description = "Hand tools" };
        var created = await repo.CreateAsync(category, CancellationToken.None).ConfigureAwait(false);
        created.Id.ShouldNotBe(Guid.Empty);

        var fetched = await repo.GetByIdAsync(created.Id, CancellationToken.None).ConfigureAwait(false);
        fetched.ShouldNotBeNull();
        fetched.Name.ShouldBe("Tools");
    }

    /// <summary>
    /// SoftDelete_And_Restore_Works
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task SoftDelete_And_Restore_Works()
    {
        var ctx = CreateContext();
        var repo = new EfCategoryRepository(ctx);

        var category = new Category { Id = Guid.NewGuid(), Name = "Garden", Description = null };
        var created = await repo.CreateAsync(category, CancellationToken.None).ConfigureAwait(false);

        var deleted = await repo.SoftDeleteAsync(created.Id, "tester", CancellationToken.None).ConfigureAwait(false);
        deleted.ShouldBeTrue();

        var afterDelete = await repo.GetByIdAsync(created.Id, CancellationToken.None).ConfigureAwait(false);
        afterDelete.ShouldBeNull(); // By default GetById ignores deleted

        var restored = await repo.RestoreAsync(created.Id, CancellationToken.None).ConfigureAwait(false);
        restored.ShouldBeTrue();

        var afterRestore = await repo.GetByIdAsync(created.Id, CancellationToken.None).ConfigureAwait(false);
        afterRestore.ShouldNotBeNull();
    }

    /// <summary>
    /// Update_Works
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Update_Works()
    {
        // Arrange
        var ctx = CreateContext();
        var repo = new EfCategoryRepository(ctx);
        var category = new Category { Id = Guid.NewGuid(), Name = "Old Name", Description = "Old Desc" };
        await repo.CreateAsync(category, CancellationToken.None).ConfigureAwait(false);

        // Act
        category.Name = "New Name";
        await repo.UpdateAsync(category, CancellationToken.None).ConfigureAwait(false);

        // Assert
        var updated = await repo.GetByIdAsync(category.Id, CancellationToken.None).ConfigureAwait(false);
        updated?.Name.ShouldBe("New Name");
    }

    /// <summary>
    /// GetList_Pagination_And_Search_Works
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task GetList_Pagination_And_Search_Works()
    {
        // Arrange
        var ctx = CreateContext();
        CleanDatabase(ctx);
        var repo = new EfCategoryRepository(ctx);

        await repo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Apple", Description = "Fruit" }, CancellationToken.None).ConfigureAwait(false);
        await repo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Banana", Description = "Fruit" }, CancellationToken.None).ConfigureAwait(false);
        await repo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Carrot", Description = "Vegetable" }, CancellationToken.None).ConfigureAwait(false);

        // Act - Search 'Fruit'
        var options = new QueryOptions { Search = "Fruit", PageNumber = 1, PageSize = 10 };
        var result = await repo.GetListAsync(options, CancellationToken.None).ConfigureAwait(false);

        // Assert
        result.TotalCount.ShouldBe(2);
        result.Items.Count.ShouldBe(2);
        result.Items.Any(x => x.Name == "Carrot").ShouldBeFalse();

        // Act - Pagination (Page 1 of size 1, sorted by Name)
        options = new QueryOptions { PageNumber = 1, PageSize = 1, Sorts = "Name" };
        var pagedResult = await repo.GetListAsync(options, CancellationToken.None).ConfigureAwait(false);

        // Assert
        pagedResult.TotalCount.ShouldBe(3);
        pagedResult.Items.Count.ShouldBe(1);
        pagedResult.Items[0].Name.ShouldBe("Apple");
    }

    /// <summary>
    /// GetById_ReturnNull_WhenNotFound
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task GetById_ReturnNull_WhenNotFound()
    {
        var ctx = CreateContext();
        var repo = new EfCategoryRepository(ctx);
        var result = await repo.GetByIdAsync(Guid.NewGuid(), CancellationToken.None).ConfigureAwait(false);
        result.ShouldBeNull();
    }

    /// <summary>
    /// GetList_Filtering_IsActive_Works
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task GetList_Filtering_IsActive_Works()
    {
        // Arrange
        var ctx = CreateContext();
        CleanDatabase(ctx);
        var repo = new EfCategoryRepository(ctx);

        var activeCat = new Category { Id = Guid.NewGuid(), Name = "Active", Description = "Active" };
        var inactiveCat = new Category { Id = Guid.NewGuid(), Name = "Inactive", Description = "Inactive" };

        await repo.CreateAsync(activeCat, CancellationToken.None).ConfigureAwait(false);

        // Inactive one needs to be deactivated
        inactiveCat.Deactivate();
        await repo.CreateAsync(inactiveCat, CancellationToken.None).ConfigureAwait(false);

        // Act - Filter Active
        var activeOptions = new QueryOptions { IsActive = true };
        var activeResult = await repo.GetListAsync(activeOptions, CancellationToken.None).ConfigureAwait(false);

        // Assert
        activeResult.TotalCount.ShouldBe(1);
        activeResult.Items.ShouldContain(x => x.Name == "Active");

        // Act - Filter Inactive
        var inactiveOptions = new QueryOptions { IsActive = false };
        var inactiveResult = await repo.GetListAsync(inactiveOptions, CancellationToken.None).ConfigureAwait(false);

        // Assert
        inactiveResult.TotalCount.ShouldBe(1);
        inactiveResult.Items.ShouldContain(x => x.Name == "Inactive");

        // Act - No Filter
        var noFilterOptions = new QueryOptions { IsActive = null };
        var noFilterResult = await repo.GetListAsync(noFilterOptions, CancellationToken.None).ConfigureAwait(false);

        // Assert
        noFilterResult.TotalCount.ShouldBe(2);
    }
}
