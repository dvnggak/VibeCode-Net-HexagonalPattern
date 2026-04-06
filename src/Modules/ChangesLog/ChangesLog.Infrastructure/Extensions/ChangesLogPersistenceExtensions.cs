// -----------------------------------------------------------------------------------
// Filename: ChangesLogPersistenceExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.ChangesLog.Domain.Repositories;
using NetCa.Modules.ChangesLog.Infrastructure.Interceptors;
using NetCa.Modules.ChangesLog.Infrastructure.Persistence;
using NetCa.Modules.ChangesLog.Infrastructure.Persistence.Initialization;
using NetCa.Modules.ChangesLog.Infrastructure.Repositories;

namespace NetCa.Modules.ChangesLog.Infrastructure.Extensions;

/// <summary>
/// DI registration helpers for ChangesLog EF Core persistence.
/// </summary>
public static class ChangesLogPersistenceExtensions
{
#if UseSqlServer
    /// <summary>
    /// Adds ChangesLog with SQL Server.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="environment">The hosting environment.</param>
    /// <param name="appSetting">Application settings.</param>
    public static void AddChangesLogSqlServer(
        this IServiceCollection services,
        IWebHostEnvironment environment,
        AppSetting? appSetting = null)
    {
        services.AddScoped<ChangesLogDbContextInitialiser>();

        services.AddDbContext<ChangesLogDbContext>((sp, options) =>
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
                options.UseSqlServer(
                    appSetting.ConnectionStrings.DefaultConnection,
                    x => x.MigrationsHistoryTable("__EFMigrationsHistory_Catalog"));

                sql.EnableRetryOnFailure(
                    appSetting.DatabaseSettings.MaxRetryCount,
                    TimeSpan.FromSeconds(appSetting.DatabaseSettings.MaxRetryDelay),
                    null);
            });
        });

        RegisterRepositories(services);
    }
#endif

#if UsePostgreSQL
    /// <summary>
    /// Adds ChangesLog with PostgreSQL.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="environment">The hosting environment.</param>
    /// <param name="appSetting">Application settings.</param>
    public static void AddChangesLogPostgres(
        this IServiceCollection services,
        IWebHostEnvironment environment,
        AppSetting? appSetting = null)
    {
        services.AddScoped<ChangesLogDbContextInitialiser>();

        services.AddDbContext<ChangesLogDbContext>((_, options) =>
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

                npgsql.MigrationsAssembly(typeof(ChangesLogDbContext).Assembly.FullName);
                npgsql.CommandTimeout(appSetting.DatabaseSettings.CommandTimeout);
                options.UseNpgsql(appSetting.ConnectionStrings.DefaultConnection, x => x.MigrationsHistoryTable("EFMigrationsHistory_ChangesLog"));
                npgsql.EnableRetryOnFailure(
                    appSetting.DatabaseSettings.MaxRetryCount,
                    TimeSpan.FromSeconds(appSetting.DatabaseSettings.MaxRetryDelay),
                    null);
            });
        });

        RegisterRepositories(services);
    }
#endif


    private static void RegisterRepositories(IServiceCollection services)
    {
        services.AddScoped<ChangeLogRepository>();
        services.AddScoped<IChangeLogRepository>(sp => sp.GetRequiredService<ChangeLogRepository>());
        services.AddScoped<ChangeLogInterceptor>();
        services.AddScoped<ISaveChangesInterceptor>(sp => sp.GetRequiredService<ChangeLogInterceptor>());
    }
}
