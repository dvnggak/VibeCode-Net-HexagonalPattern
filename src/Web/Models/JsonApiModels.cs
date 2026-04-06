// -----------------------------------------------------------------------------------
// Filename: JsonApiModels.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Globalization;

namespace NetCa.Web.Models;

/// <summary>
/// JSON:API version object.
/// </summary>
/// <param name="Version">JSON:API spec version string.</param>
public sealed record JsonApiVersion(string Version = "1.1");

/// <summary>
/// JSON:API links object.
/// </summary>
/// <param name="Self">Self link.</param>
/// <param name="Next">Next page link.</param>
/// <param name="Prev">Previous page link.</param>
public sealed record JsonApiLinks(
    string? Self = null,
    string? Next = null,
    string? Prev = null);

/// <summary>
/// JSON:API resource object.
/// </summary>
/// <typeparam name="TAttributes">Resource attributes type.</typeparam>
/// <param name="Type">Resource type.</param>
/// <param name="Id">Resource id.</param>
/// <param name="Attributes">Resource attributes.</param>
public sealed record JsonApiResource<TAttributes>(
    string Type,
    string Id,
    TAttributes Attributes);

/// <summary>
/// JSON:API document wrapper.
/// </summary>
/// <typeparam name="TData">Document data type.</typeparam>
/// <param name="Data">Primary data.</param>
public sealed record JsonApiDocument<TData>(TData Data)
{
    /// <summary>
    /// Gets JSON:API version information.
    /// </summary>
    public JsonApiVersion Jsonapi { get; init; } = new();

    /// <summary>
    /// Gets top-level links.
    /// </summary>
    public JsonApiLinks? Links { get; init; }

    /// <summary>
    /// Gets top-level meta information.
    /// </summary>
    public object? Meta { get; init; }
}

/// <summary>
/// JSON:API error object.
/// </summary>
/// <param name="Status">HTTP status code as string.</param>
/// <param name="Title">Short, human-readable summary of the problem.</param>
/// <param name="Detail">Human-readable explanation specific to this occurrence.</param>
public sealed record JsonApiError(
    string Status,
    string Title,
    string? Detail = null);

/// <summary>
/// JSON:API errors document.
/// </summary>
/// <param name="Errors">Error objects.</param>
public sealed record JsonApiErrorsDocument(IReadOnlyList<JsonApiError> Errors)
{
    /// <summary>
    /// Gets JSON:API version information.
    /// </summary>
    public JsonApiVersion Jsonapi { get; init; } = new();

    /// <summary>
    /// Gets top-level meta information.
    /// </summary>
    public object? Meta { get; init; }
}

/// <summary>
/// Pagination metadata.
/// </summary>
/// <param name="TotalCount">Total items count.</param>
/// <param name="PageNumber">Current page number.</param>
/// <param name="PageSize">Page size.</param>
public sealed record JsonApiPaginationMeta(
    long TotalCount,
    int PageNumber,
    int PageSize);

internal static class JsonApiMapper
{
    internal const string ContentType = "application/vnd.api+json";

    internal static IResult Ok<T>(JsonApiDocument<T> document)
    {
        return Results.Json(document, contentType: ContentType, statusCode: StatusCodes.Status200OK);
    }

    internal static IResult Created<T>(JsonApiDocument<T> document)
    {
        return Results.Json(document, contentType: ContentType, statusCode: StatusCodes.Status201Created);
    }

    internal static JsonApiLinks CreateSelfLink(HttpRequest request)
    {
        var currentQuery = request.Query.ToDictionary<KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues>, string, string?>(
            x => x.Key,
            x => x.Value.ToString(),
            StringComparer.OrdinalIgnoreCase);

        return new JsonApiLinks(Self: BuildAbsoluteUrl(request, currentQuery));
    }

    internal static JsonApiLinks CreatePagedLinks<T>(HttpRequest request, PagedResult<T> result)
    {
        var currentQuery = request.Query.ToDictionary<KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues>, string, string?>(
            x => x.Key,
            x => x.Value.ToString(),
            StringComparer.OrdinalIgnoreCase);
        var self = BuildAbsoluteUrl(request, currentQuery);

        var next = (result.PageNumber * result.PageSize) < result.TotalCount
            ? BuildAbsoluteUrl(request, WithPageNumber(currentQuery, result.PageNumber + 1))
            : null;

        var prev = result.PageNumber > 1
            ? BuildAbsoluteUrl(request, WithPageNumber(currentQuery, result.PageNumber - 1))
            : null;

        return new JsonApiLinks(Self: self, Next: next, Prev: prev);
    }

    internal static JsonApiErrorsDocument NotFound(string? detail = null)
    {
        return NotFound("Not Found", detail);
    }

    internal static JsonApiErrorsDocument NotFound(string title, string? detail)
    {
        return new JsonApiErrorsDocument([new JsonApiError("404", title, detail)]);
    }

    internal static JsonApiErrorsDocument BadRequest(string title, string? detail = null)
    {
        return new JsonApiErrorsDocument([new JsonApiError("400", title, detail)]);
    }

    internal static JsonApiErrorsDocument Forbidden(string title, string? detail = null)
    {
        return new JsonApiErrorsDocument([new JsonApiError("403", title, detail)]);
    }

    internal static JsonApiErrorsDocument Unauthorized(string title, string? detail = null)
    {
        return new JsonApiErrorsDocument([new JsonApiError("401", title, detail)]);
    }

    internal static JsonApiErrorsDocument InternalServerError(string? detail = null)
    {
        return new JsonApiErrorsDocument([new JsonApiError("500", "An unexpected error occurred.", detail)]);
    }

    internal static object CreateErrorMeta(HttpContext ctx, int statusCode)
    {
        var type = statusCode switch
        {
            StatusCodes.Status400BadRequest => "urn:problem:bad-request",
            StatusCodes.Status401Unauthorized => "urn:problem:unauthorized",
            StatusCodes.Status403Forbidden => "urn:problem:forbidden",
            StatusCodes.Status404NotFound => "urn:problem:not-found",
            _ => "urn:problem:internal-server-error"
        };

        return new
        {
            requestId = ctx.TraceIdentifier,
            instance = ctx.Request.Path.Value,
            timestamp = DateTimeOffset.UtcNow,
            type
        };
    }

    private static Dictionary<string, string?> WithPageNumber(Dictionary<string, string?> query, int pageNumber)
    {
        var copy = new Dictionary<string, string?>(query, StringComparer.OrdinalIgnoreCase)
        {
            ["pageNumber"] = pageNumber.ToString(CultureInfo.InvariantCulture)
        };

        return copy;
    }

    private static string BuildAbsoluteUrl(HttpRequest request, IReadOnlyDictionary<string, string?> query)
    {
        var baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}{request.Path}";
        var queryString = query.Count == 0 ? QueryString.Empty : QueryString.Create(query);
        return baseUrl + queryString.ToUriComponent();
    }
}
