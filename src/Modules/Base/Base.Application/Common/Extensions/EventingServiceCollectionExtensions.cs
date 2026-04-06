// -----------------------------------------------------------------------------------
// Filename: EventingServiceCollectionExtensions.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore.Diagnostics;
using NetCa.Modules.Base.Application.Common.Eventing;

namespace NetCa.Modules.Base.Application.Common.Extensions;

/// <summary>
/// Eventing service collection extensions.
/// </summary>
public static class EventingServiceCollectionExtensions
{
    /// <summary>
    /// Add eventing services to the service collection.
    /// </summary>
    /// <param name="services"></param>
    public static void AddEventingServices(this IServiceCollection services)
    {
        services.AddSingleton<IEventPublisher, DomainEventPublisher>();
        services.AddScoped<DispatchDomainEventsInterceptor>();
        services.AddScoped<ISaveChangesInterceptor>(sp => sp.GetRequiredService<DispatchDomainEventsInterceptor>());
    }
}
