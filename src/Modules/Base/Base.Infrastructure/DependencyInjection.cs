// -----------------------------------------------------------------------------------
// Filename: DependencyInjection.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.Base.Infrastructure.Messaging;
using NetCa.Modules.Base.Infrastructure.Messaging.EventHubs;
using NetCa.Modules.Base.Infrastructure.Services.Cache;

namespace NetCa.Modules.Base.Infrastructure;

/// <summary>
/// Dependency injection configuration for Base.Infrastructure.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Base infrastructure services to the DI container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="appSetting">The application settings.</param>
    public static void AddBaseInfrastructure(this IServiceCollection services, AppSetting appSetting)
    {
        services.AddSingleton<IRedisService, RedisService>();

        if (appSetting.RedisServer.IsEnabled)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = appSetting.RedisServer.Server;
                options.InstanceName = appSetting.RedisServer.InstanceName;
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        if (appSetting.MessagingSettings.IsEnabled)
        {
            services.AddSingleton<IMessagePublisher>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<EventHubPublisher>>();
                return new EventHubPublisher(appSetting.MessagingSettings, logger);
            });

            services.AddSingleton<IMessageSubscriber>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<EventHubSubscriber>>();
                return new EventHubSubscriber(appSetting.MessagingSettings, logger);
            });
        }
        else
        {
            services.AddSingleton<IMessagePublisher, NullMessagePublisher>();
            services.AddSingleton<IMessageSubscriber, NullMessageSubscriber>();
        }
    }
}
