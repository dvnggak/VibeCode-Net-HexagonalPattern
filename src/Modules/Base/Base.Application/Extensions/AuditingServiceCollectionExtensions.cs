// -----------------------------------------------------------------------------------
// Filename: AuditingServiceCollectionExtensions.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore.Diagnostics;
using NetCa.Modules.Base.Application.Common.Extensions;

namespace NetCa.Modules.Base.Application.Extensions;

/// <summary>
/// AuditingServiceCollectionExtensions
/// </summary>
public static class AuditingServiceCollectionExtensions
{
    /// <summary>
    /// AddAuditingServices
    /// </summary>
    /// <param name="services"></param>
    public static void AddAuditingServices(this IServiceCollection services)
    {
        services.AddScoped<AuditableEntitySaveChangesInterceptor>();
        services.AddScoped<ISaveChangesInterceptor>(sp => sp.GetRequiredService<AuditableEntitySaveChangesInterceptor>());
    }
}
