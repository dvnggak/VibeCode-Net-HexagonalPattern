// -----------------------------------------------------------------------------------
// Filename: ChangesLogDbInitializer.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace NetCa.Modules.ChangesLog.Infrastructure.Persistence.Initialization;

/// <summary>
/// Initializes the ChangesLog database.
/// </summary>
public class ChangesLogDbContextInitialiser
{
    private readonly ChangesLogDbContext _dbContext;
    private readonly ILogger<ChangesLogDbContextInitialiser> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChangesLogDbContextInitialiser"/> class.
    /// </summary>
    /// <param name="dbContext">The ChangesLog database context.</param>
    /// <param name="logger">The logger.</param>
    public ChangesLogDbContextInitialiser(ChangesLogDbContext dbContext, ILogger<ChangesLogDbContextInitialiser> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Applies pending migrations for the ChangesLog database.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public virtual async Task InitialiseAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Applying ChangesLog database migrations...");
            await _dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogInformation("ChangesLog database migrations applied successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while migrating ChangesLogDbContext");
        }
    }
}
