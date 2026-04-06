// -----------------------------------------------------------------------------------
// Filename: WebApplicationExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Infrastructure.Persistence.Initialization;
using NetCa.Modules.ChangesLog.Infrastructure.Persistence.Initialization;

namespace NetCa.Web.Exstensions;

internal static class WebApplicationExtensions
{
    internal static async Task InitialiseDatabaseAsync(this WebApplication app, AppSetting appSetting)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        try
        {
            var catalogInitialiser = services.GetRequiredService<CatalogDbContextInitialiser>();
            if (appSetting.DatabaseSettings.Migrations)
            {
                await catalogInitialiser.InitialiseAsync().ConfigureAwait(false);
            }

            if (appSetting.DatabaseSettings.SeedData)
            {
                await catalogInitialiser.SeedAsync().ConfigureAwait(false);
            }

            var changesLogInitialiser = services.GetRequiredService<ChangesLogDbContextInitialiser>();
            if (appSetting.DatabaseSettings.Migrations)
            {
                await changesLogInitialiser.InitialiseAsync().ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while initialising the database");
        }
    }
}
