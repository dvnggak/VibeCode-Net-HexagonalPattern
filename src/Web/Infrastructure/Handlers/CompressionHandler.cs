// -----------------------------------------------------------------------------------
// Filename: CompressionHandler.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;

namespace NetCa.Web.Infrastructure.Handler;

/// <summary>
/// CompressionHandler
/// </summary>
public static class CompressionHandler
{
    private static readonly string[] ConfigureOptions =
    [
        "application/json",
                "application/vnd.api+json",
                "application/problem+json",
                "text/plain",
                "image/jpeg",
                "image/png",
                "image/svg+xml",
                "application/wasm",
                "application/javascript",
                "text/css"
    ];

    /// <summary>
    /// ApplyCompress
    /// </summary>
    /// <param name="services"></param>
    public static void ApplyCompress(IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            var mimeTypes = ConfigureOptions;
            options.EnableForHttps = true;
            options.MimeTypes = mimeTypes;
            options.Providers.Add<GzipCompressionProvider>();
            options.Providers.Add<BrotliCompressionProvider>();
        });

        services.Configure<BrotliCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Optimal;
        });
        services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Optimal;
        });
    }
}

/// <summary>
/// AddCompressionHandlerExtension
/// </summary>
public static class AddCompressionHandlerExtension
{
    /// <summary>
    /// AddCompressionHandler
    /// </summary>
    /// <param name="services"></param>
    public static void AddCompressionHandler(this IServiceCollection services)
    {
        CompressionHandler.ApplyCompress(services);
    }
}
