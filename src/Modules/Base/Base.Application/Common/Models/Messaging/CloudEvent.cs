// -----------------------------------------------------------------------------------
// Filename: CloudEvent.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Text.Json.Serialization;

namespace NetCa.Modules.Base.Application.Common.Models.Messaging;

/// <summary>
/// Gets or sets a message envelope following the CloudEvents specification.
/// </summary>
/// <typeparam name="T">The type of the message payload.</typeparam>
public record CloudEvent<T>
    where T : class
{
    /// <summary>
    /// Gets the event identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Gets the source of the event.
    /// </summary>
    [JsonPropertyName("source")]
    public string Source { get; init; } = string.Empty;

    /// <summary>
    /// Gets the type of the event.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = typeof(T).Name;

    /// <summary>
    /// Gets the CloudEvents specification version.
    /// </summary>
    [JsonPropertyName("specversion")]
    public string SpecVersion { get; init; } = "1.0";

    /// <summary>
    /// Gets the time the event occurred.
    /// </summary>
    [JsonPropertyName("time")]
    public DateTimeOffset Time { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets the content type of the data.
    /// </summary>
    [JsonPropertyName("datacontenttype")]
    public string DataContentType { get; init; } = "application/json";

    /// <summary>
    /// Gets the message payload.
    /// </summary>
    [JsonPropertyName("data")]
    public T? Data { get; init; }

    /// <summary>
    /// Gets the trace parent for distributed tracing.
    /// </summary>
    [JsonPropertyName("traceparent")]
    public string? TraceParent { get; init; }
}
