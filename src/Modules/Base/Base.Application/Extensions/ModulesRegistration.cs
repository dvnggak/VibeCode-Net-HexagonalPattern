// -----------------------------------------------------------------------------------
// Filename: ModulesRegistration.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.AspNetCore.Hosting;
using NetCa.Modules.Base.Application.Abstractions;

namespace NetCa.Modules.Base.Application.Extensions;

/// <summary>
/// Aggregates DI registration across modules.
/// </summary>
public static class ModulesRegistration
{
    /// <summary>
    /// Discover and register all modules implementing <see cref="IModuleInstaller"/>.
    /// </summary>
    /// <param name="services">The application's service collection.</param>
    /// <param name="environment">The application's environment.</param>
    public static void AddModules(this IServiceCollection services, IWebHostEnvironment environment)
    {
        var assemblies = GetAssemblies();

        foreach (var assembly in assemblies)
        {
            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t is not null).Cast<Type>().ToArray();
            }

            foreach (var type in types)
            {
                if (type.IsAbstract || type.IsInterface)
                {
                    continue;
                }

                if (!typeof(IModuleInstaller).IsAssignableFrom(type))
                {
                    continue;
                }

                try
                {
                    var installer = (IModuleInstaller?)Activator.CreateInstance(type);
                    installer?.Install(services, environment);
                }
                catch
                {
                    // intentionally ignore to avoid failing host startup; rely on host logging if needed
                }
            }
        }
    }

    private static IEnumerable<Assembly> GetAssemblies()
    {
        var loaded = AppDomain.CurrentDomain.GetAssemblies().ToList();

        foreach (var assemblyPath in DiscoverModuleAssemblyPaths())
        {
            var alreadyLoaded = loaded.Any(a =>
                string.Equals(a.Location, assemblyPath, StringComparison.OrdinalIgnoreCase));

            if (alreadyLoaded)
            {
                continue;
            }

            try
            {
                var asm = AssemblyLoadContext.Default.LoadFromAssemblyPath(assemblyPath);
                loaded.Add(asm);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Failed to load module assembly '{0}'. {1}", assemblyPath, ex);
            }
        }

        return loaded.Where(IsModuleAssembly);
    }

    private static IEnumerable<string> DiscoverModuleAssemblyPaths()
    {
        var baseDir = AppContext.BaseDirectory;
        if (!Directory.Exists(baseDir))
        {
            return Array.Empty<string>();
        }

        return Directory.EnumerateFiles(baseDir, "*.dll", SearchOption.TopDirectoryOnly)
            .Where(path =>
            {
                var fileName = Path.GetFileNameWithoutExtension(path);
                return IsModuleAssemblyName(fileName);
            });
    }

    private static bool IsModuleAssembly(Assembly assembly)
    {
        var name = assembly.GetName().Name;
        return name is not null && IsModuleAssemblyName(name);
    }

    private static bool IsModuleAssemblyName(string? assemblyName)
    {
        return assemblyName is not null
               && assemblyName.Contains(".Modules.", StringComparison.Ordinal)
               && (assemblyName.EndsWith(".Application", StringComparison.Ordinal)
                   || assemblyName.EndsWith(".Infrastructure", StringComparison.Ordinal));
    }
}
