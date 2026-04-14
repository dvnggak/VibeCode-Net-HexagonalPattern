// -----------------------------------------------------------------------------------
// Filename: TracingHeaderHandler.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace NetCa.Web.Infrastructure.Handlers;

/// <summary>
/// Handler to inject tracing headers (request-id, b3, app-info) into outgoing HTTP requests.
/// </summary>
public class TracingHeaderHandler(
    IHttpContextAccessor httpContextAccessor,
    AppSetting appSetting)
    : DelegatingHandler
{
    /// <summary>
    /// Send an HTTP request with tracing headers.
    /// </summary>
    /// <param name="request">The HTTP request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var context = httpContextAccessor.HttpContext;
        var incoming = context?.Request.Headers;

        // Extract trace ID & span ID if they already exist
        var traceId = GetHeaderValue(incoming, "x-b3-traceid") ?? GenerateId(16);
        var parentSpanId = GetHeaderValue(incoming, "x-b3-spanid");
        var requestId = GetHeaderValue(incoming, "x-request-id") ?? Guid.NewGuid().ToString();

        var spanId = GenerateId(16); // new span for this hop

        // Inject headers into the request
        TrySetHeader(request, "x-request-id", requestId);
        TrySetHeader(request, "x-b3-traceid", traceId);
        TrySetHeader(request, "x-b3-spanid", spanId);
        TrySetHeader(request, "x-b3-sampled", "1");
        TrySetHeader(request, "x-b3-flags", "0");

        if (!string.IsNullOrWhiteSpace(parentSpanId))
        {
            TrySetHeader(request, "x-b3-parentspanid", parentSpanId);
        }

        TrySetHeader(request, "x-app-source", appSetting.OpenTelemetry.ResourceAttributes.ServiceName ?? "unknown");
        TrySetHeader(request, "x-app-version", appSetting.OpenTelemetry.ResourceAttributes.ServiceVersion ?? "unknown");

        return await base.SendAsync(request, cancellationToken);
    }

    private static string? GetHeaderValue(IHeaderDictionary? headers, string key)
    {
        return headers is not null && headers.TryGetValue(key, out var value) && value.Count > 0
            ? value[0]
            : null;
    }

    private static string GenerateId(int length) => Guid.NewGuid().ToString("N")[..length];

    private static void TrySetHeader(HttpRequestMessage request, string key, string value)
    {
        if (!request.Headers.Contains(key))
        {
            request.Headers.TryAddWithoutValidation(key, value);
        }
    }
}
