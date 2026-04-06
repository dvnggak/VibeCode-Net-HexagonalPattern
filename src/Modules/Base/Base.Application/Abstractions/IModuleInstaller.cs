// -----------------------------------------------------------------------------------
// Filename: IModuleInstaller.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;

namespace NetCa.Modules.Base.Application.Abstractions;

/// <summary>
/// Defines a contract for module-level DI registration.
/// </summary>
public interface IModuleInstaller
{
    /// <summary>
    /// Install services for a module into the provided service collection.
    /// </summary>
    /// <param name="services">The application's service collection.</param>
    /// <param name="environment">The application's environment.</param>
    void Install(IServiceCollection services, IWebHostEnvironment environment);
}
