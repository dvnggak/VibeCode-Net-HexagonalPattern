// -----------------------------------------------------------------------------------
// Filename: ProductRepositoryTests.cs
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
/// ProductRepositoryTests
/// </summary>
public sealed class ProductRepositoryTests : RepositoryTestBase
{
    /// <summary>
    /// Create_And_GetList_With_Search_Works
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Create_And_GetList_With_Search_Works()
    {
        var ctx = CreateContext();
        CleanDatabase(ctx);
        var catRepo = new EfCategoryRepository(ctx);
        var prodRepo = new EfProductRepository(ctx);

        var cat = await catRepo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Electronics", Description = null }, CancellationToken.None).ConfigureAwait(false);

        var p1 = new Product { Id = Guid.NewGuid(), CategoryId = cat.Id, Name = "Laptop", Description = "Gaming laptop", Price = 1500m };
        var p2 = new Product { Id = Guid.NewGuid(), CategoryId = cat.Id, Name = "Mouse", Description = "Wireless mouse", Price = 40m };
        var p3 = new Product { Id = Guid.NewGuid(), CategoryId = cat.Id, Name = "Monitor", Description = "4K monitor", Price = 500m };
        await prodRepo.CreateAsync(p1, CancellationToken.None).ConfigureAwait(false);
        await prodRepo.CreateAsync(p2, CancellationToken.None).ConfigureAwait(false);
        await prodRepo.CreateAsync(p3, CancellationToken.None).ConfigureAwait(false);

        var result = await prodRepo.GetListAsync(new QueryOptions { PageNumber = 1, PageSize = 10, Search = "mo" }, CancellationToken.None).ConfigureAwait(false);

        result.TotalCount.ShouldBe(2);
        result.Items.Count.ShouldBe(2);
        result.Items.ShouldContain(x => x.Name == "Mouse");
        result.Items.ShouldContain(x => x.Name == "Monitor");
    }

    /// <summary>
    /// SoftDelete_And_Restore_Works
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task SoftDelete_And_Restore_Works()
    {
        var ctx = CreateContext();
        var catRepo = new EfCategoryRepository(ctx);
        var prodRepo = new EfProductRepository(ctx);

        var cat = await catRepo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Office", Description = null }, CancellationToken.None).ConfigureAwait(false);
        var prod = await prodRepo.CreateAsync(new Product { Id = Guid.NewGuid(), CategoryId = cat.Id, Name = "Chair", Description = null, Price = 100m }, CancellationToken.None).ConfigureAwait(false);

        (await prodRepo.GetByIdAsync(prod.Id, CancellationToken.None).ConfigureAwait(false)).ShouldNotBeNull();

        var deleted = await prodRepo.SoftDeleteAsync(prod.Id, "tester", CancellationToken.None).ConfigureAwait(false);
        deleted.ShouldBeTrue();
        (await prodRepo.GetByIdAsync(prod.Id, CancellationToken.None).ConfigureAwait(false)).ShouldBeNull();

        var restored = await prodRepo.RestoreAsync(prod.Id, CancellationToken.None).ConfigureAwait(false);
        restored.ShouldBeTrue();
        (await prodRepo.GetByIdAsync(prod.Id, CancellationToken.None).ConfigureAwait(false)).ShouldNotBeNull();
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
        var catRepo = new EfCategoryRepository(ctx);
        var prodRepo = new EfProductRepository(ctx);

        var cat = await catRepo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Tech", Description = "Technology" }, CancellationToken.None).ConfigureAwait(false);
        var prod = new Product { Id = Guid.NewGuid(), CategoryId = cat.Id, Name = "Old Phone", Price = 500m };
        await prodRepo.CreateAsync(prod, CancellationToken.None).ConfigureAwait(false);

        // Act
        prod.Name = "New Phone";
        prod.Price = 600m;
        await prodRepo.UpdateAsync(prod, CancellationToken.None).ConfigureAwait(false);

        // Assert
        var updated = await prodRepo.GetByIdAsync(prod.Id, CancellationToken.None).ConfigureAwait(false);
        updated!.Name.ShouldBe("New Phone");
        updated.Price.ShouldBe(600m);
    }

    /// <summary>
    /// GetById_ReturnNull_WhenNotFound
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task GetById_ReturnNull_WhenNotFound()
    {
        var ctx = CreateContext();
        var repo = new EfProductRepository(ctx);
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
        var catRepo = new EfCategoryRepository(ctx);
        var prodRepo = new EfProductRepository(ctx);

        var cat = await catRepo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Category", Description = null }, CancellationToken.None).ConfigureAwait(false);

        var activeProd = new Product { Id = Guid.NewGuid(), CategoryId = cat.Id, Name = "Active Product", Price = 10m };

        await prodRepo.CreateAsync(activeProd, CancellationToken.None).ConfigureAwait(false);

        var inactiveProd = new Product { Id = Guid.NewGuid(), CategoryId = cat.Id, Name = "Inactive Product", Price = 10m };
        inactiveProd.Deactivate();
        await prodRepo.CreateAsync(inactiveProd, CancellationToken.None).ConfigureAwait(false);

        // Act - Filter Active
        var activeResult = await prodRepo.GetListAsync(new QueryOptions { IsActive = true }, CancellationToken.None).ConfigureAwait(false);

        // Assert
        activeResult.TotalCount.ShouldBe(1);
        activeResult.Items.ShouldContain(x => x.Name == "Active Product");

        // Act - Filter Inactive
        var inactiveResult = await prodRepo.GetListAsync(new QueryOptions { IsActive = false }, CancellationToken.None).ConfigureAwait(false);

        // Assert
        inactiveResult.TotalCount.ShouldBe(1);
        inactiveResult.Items.ShouldContain(x => x.Name == "Inactive Product");
    }

    /// <summary>
    /// GetList_Filtering_CategoryId_Works
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task GetList_Filtering_CategoryId_Works()
    {
        // Arrange
        var ctx = CreateContext();
        CleanDatabase(ctx);
        var catRepo = new EfCategoryRepository(ctx);
        var prodRepo = new EfProductRepository(ctx);

        var cat1 = await catRepo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Cat1", Description = null }, CancellationToken.None).ConfigureAwait(false);
        var cat2 = await catRepo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = "Cat2", Description = null }, CancellationToken.None).ConfigureAwait(false);

        await prodRepo.CreateAsync(new Product { Id = Guid.NewGuid(), CategoryId = cat1.Id, Name = "P1", Price = 10m }, CancellationToken.None).ConfigureAwait(false);
        await prodRepo.CreateAsync(new Product { Id = Guid.NewGuid(), CategoryId = cat1.Id, Name = "P2", Price = 10m }, CancellationToken.None).ConfigureAwait(false);
        await prodRepo.CreateAsync(new Product { Id = Guid.NewGuid(), CategoryId = cat2.Id, Name = "P3", Price = 10m }, CancellationToken.None).ConfigureAwait(false);

        // Act - Filter Cat1
        var cat1Result = await prodRepo.GetListAsync(new QueryOptions(), cat1.Id, CancellationToken.None).ConfigureAwait(false);

        // Assert
        cat1Result.TotalCount.ShouldBe(2);
        cat1Result.Items.All(x => x.CategoryId == cat1.Id).ShouldBeTrue();

        // Act - Filter Cat2
        var cat2Result = await prodRepo.GetListAsync(new QueryOptions(), cat2.Id, CancellationToken.None).ConfigureAwait(false);

        // Assert
        cat2Result.TotalCount.ShouldBe(1);
        cat2Result.Items.All(x => x.CategoryId == cat2.Id).ShouldBeTrue();
    }
}
