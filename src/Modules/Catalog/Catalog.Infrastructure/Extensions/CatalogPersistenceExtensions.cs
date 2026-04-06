// -----------------------------------------------------------------------------------
// Filename: CatalogPersistenceExtensions.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Hosting;
using NetCa.Modules.Base.Application.Common.Extensions;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.Base.Application.Extensions;
using NetCa.Modules.Catalog.Infrastructure.Persistence.Initialization;
using NetCa.Modules.Catalog.Infrastructure.Repositories;

namespace NetCa.Modules.Catalog.Infrastructure.Extensions;

/// <summary>
/// DI registration helpers for Catalog EF Core persistence.
/// </summary>
public static class CatalogPersistenceExtensions
{
#if UseSqlServer
    /// <summary>
    /// AddCatalogSqlServer
    /// </summary>
    /// <param name="services"></param>
    /// <param name="environment"></param>
    /// <param name="appSetting"></param>
    public static void AddCatalogSqlServer(
        this IServiceCollection services,
        IWebHostEnvironment environment,
        AppSetting? appSetting = null)
    {
        services.AddIdentityServices();
        services.AddAuditingServices();
        services.AddEventingServices();
        services.AddScoped<CatalogDbContextInitialiser>();

        services.AddDbContext<CatalogDbContext>((sp, options) =>
        {
            options.UseSqlServer(appSetting?.ConnectionStrings.DefaultConnection, sql =>
            {
                if (appSetting?.DatabaseSettings is null)
                {
                    return;
                }

                if (!environment.IsProduction())
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }

                sql.CommandTimeout(appSetting.DatabaseSettings.CommandTimeout);
                sql.EnableRetryOnFailure(
                    appSetting.DatabaseSettings.MaxRetryCount,  TimeSpan.FromSeconds(appSetting.DatabaseSettings.MaxRetryDelay), null);
            });

            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
        });

        RegisterEfRepositories(services);
    }
#endif
#if UsePostgreSQL
    /// <summary>
    /// AddCatalogPostgres
    /// </summary>
    /// <param name="services"></param>
    /// <param name="environment"></param>
    /// <param name="appSetting"></param>
    public static void AddCatalogPostgres(
        this IServiceCollection services,
        IWebHostEnvironment environment,
        AppSetting? appSetting = null)
    {
        services.AddIdentityServices();
        services.AddAuditingServices();
        services.AddEventingServices();
        services.AddScoped<CatalogDbContextInitialiser>();

        services.AddDbContext<CatalogDbContext>((sp, options) =>
        {
            options.UseNpgsql(appSetting?.ConnectionStrings.DefaultConnection, npgsql =>
            {
                if (appSetting?.DatabaseSettings is null)
                {
                    return;
                }

                if (!environment.IsProduction())
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }

                npgsql.MigrationsAssembly(
                    typeof(CatalogDbContext).Assembly.FullName
                );
                npgsql.CommandTimeout(appSetting.DatabaseSettings.CommandTimeout);
                options.UseNpgsql(appSetting.ConnectionStrings.DefaultConnection, x => x.MigrationsHistoryTable("__EFMigrationsHistory_Catalog"));
                npgsql.EnableRetryOnFailure(
                    appSetting.DatabaseSettings.MaxRetryCount,  TimeSpan.FromSeconds(appSetting.DatabaseSettings.MaxRetryDelay), null);
            });

            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
        });

        RegisterEfRepositories(services);
    }
#endif

    private static void RegisterEfRepositories(IServiceCollection services)
    {
        services.AddScoped<EfProductRepository>();
        services.AddScoped<EfCategoryRepository>();
        services.AddScoped<IProductRepository>(sp => sp.GetRequiredService<EfProductRepository>());
        services.AddScoped<ICategoryRepository>(sp => sp.GetRequiredService<EfCategoryRepository>());
    }
}
