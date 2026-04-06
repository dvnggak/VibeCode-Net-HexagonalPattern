// -----------------------------------------------------------------------------------
// Filename: CatalogDbInitializer.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Infrastructure.Persistence.Initialization;

/// <summary>
/// Initializes and migrates the Catalog database.
/// </summary>
public class CatalogDbContextInitialiser
{
    private readonly CatalogDbContext _dbContext;
    private readonly ILogger<CatalogDbContextInitialiser> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogDbContextInitialiser"/> class.
    /// </summary>
    /// <param name="dbContext"></param>
    /// <param name="logger"></param>
    public CatalogDbContextInitialiser(CatalogDbContext dbContext, ILogger<CatalogDbContextInitialiser> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// InitializeAsync
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public virtual async Task InitialiseAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Applying CatalogDbContext database migrations...");
            await _dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogInformation("CatalogDbContext database migrations applied successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while migrating CatalogDbContext");
        }
    }

    /// <summary>
    /// Seeds the Catalog database with initial data.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public virtual async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (await _dbContext.Categories.AnyAsync(cancellationToken).ConfigureAwait(false))
            {
                return;
            }

            var hydraulic = new Category
            {
                Id = Guid.NewGuid(),
                Name = "Hydraulic",
                Description = "Kategori hydraulic",
                IsActive = true
            };

            var electrical = new Category
            {
                Id = Guid.NewGuid(),
                Name = "Electrical",
                Description = "Kategori electrical",
                IsActive = true
            };

            var engine = new Category
            {
                Id = Guid.NewGuid(),
                Name = "Engine",
                Description = "Kategori engine",
                IsActive = true
            };

            await _dbContext.Categories.AddRangeAsync([hydraulic, electrical, engine], cancellationToken).ConfigureAwait(false);

            var products = new[]
            {
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Hydraulic Pump",
                    Description = "Pompa hydraulic",
                    Price = 123.45m,
                    CategoryId = hydraulic.Id,
                    IsActive = true
                },
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Alternator",
                    Description = "Alternator electrical",
                    Price = 456.78m,
                    CategoryId = electrical.Id,
                    IsActive = true
                },
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Oil Filter",
                    Description = "Filter oli engine",
                    Price = 25.00m,
                    CategoryId = engine.Id,
                    IsActive = true
                }
            };

            await _dbContext.Products.AddRangeAsync(products, cancellationToken).ConfigureAwait(false);
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding CatalogDbContext");
        }
    }
}
