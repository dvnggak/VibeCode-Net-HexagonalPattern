// -----------------------------------------------------------------------------------
// Filename: IdempotentRequestHandlerMiddleware.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Text.Json;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Web.Models;

namespace NetCa.Web.Infrastructure.Handlers;

/// <summary>
/// Cached response data for idempotency handling.
/// Stores the HTTP status code, content type, and serialized response body.
/// </summary>
public record IdempotencyCacheResponse
{
    /// <summary>
    /// Gets or sets the processing status. Values: "Processing", "Completed".
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the HTTP status code of the original response.
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Gets or sets the content type of the original response.
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the serialized response body.
    /// </summary>
    public string ResponseBody { get; set; } = string.Empty;
}

/// <summary>
/// Middleware that handles idempotent request processing using Redis.
/// Intercepts state-altering HTTP methods (POST, PUT, PATCH, DELETE) with an
/// <c>Idempotency-Key</c> header, caches successful responses, and returns
/// cached responses for duplicate requests. Returns a JSON:API-compliant
/// 409 Conflict if a request with the same key is already being processed.
/// Gracefully degrades when Redis is unavailable — requests proceed normally.
/// </summary>
public class IdempotentRequestHandlerMiddleware(RequestDelegate next)
{
    /// <summary>
    /// Invokes the idempotency middleware logic.
    /// </summary>
    /// <param name="context">The HTTP context for the current request.</param>
    /// <param name="redisService">The Redis service for cache operations.</param>
    /// <param name="currentUser">The current authenticated user.</param>
    /// <param name="logger">The logger instance.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public async Task InvokeAsync(
        HttpContext context,
        IRedisService redisService,
        ICurrentUser currentUser,
        ILogger<IdempotentRequestHandlerMiddleware> logger)
    {
        var method = context.Request.Method;
        if (method != HttpMethods.Post &&
            method != HttpMethods.Put &&
            method != HttpMethods.Patch &&
            method != HttpMethods.Delete)
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        if (!context.Request.Headers.TryGetValue("Idempotency-Key", out var idempotencyKeyValues))
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        var idempotencyKey = idempotencyKeyValues.ToString();
        var userId = currentUser.UserId ?? "anonymous";
        var path = context.Request.Path.ToString().Replace("/", "_");
        var redisKey = $"idempotency:{path}:{userId}:{idempotencyKey}";

        // Try to check the cache. If Redis is unavailable, proceed normally.
        IdempotencyCacheResponse? cacheResult;
        try
        {
            cacheResult = await redisService.GetAsync<IdempotencyCacheResponse>(redisKey, context.RequestAborted).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.LogWarning(ex, "Redis unavailable during idempotency check for key {Key}. Proceeding without idempotency", redisKey);
            }

            await next(context).ConfigureAwait(false);
            return;
        }

        if (cacheResult != null)
        {
            switch (cacheResult.Status)
            {
                case "Processing":
                    {
                        context.Response.StatusCode = StatusCodes.Status409Conflict;
                        context.Response.ContentType = JsonApiMapper.ContentType;

                        var errorDoc = new JsonApiErrorsDocument(
                            [new JsonApiError("409", "Conflict", "Duplicate request is currently being processed.")])
                        {
                            Meta = JsonApiMapper.CreateErrorMeta(context, StatusCodes.Status409Conflict)
                        };

                        await context.Response.WriteAsync(JsonSerializer.Serialize(errorDoc)).ConfigureAwait(false);
                        return;
                    }

                case "Completed":
                    context.Response.StatusCode = cacheResult.StatusCode;
                    context.Response.ContentType = cacheResult.ContentType;
                    await context.Response.WriteAsync(cacheResult.ResponseBody).ConfigureAwait(false);
                    return;
            }
        }

        // Set to processing — if Redis fails, still execute the request
        try
        {
            await redisService.SetAsync(redisKey, new IdempotencyCacheResponse { Status = "Processing" }, TimeSpan.FromMinutes(2), context.RequestAborted).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.LogWarning(ex, "Redis unavailable when setting processing status for key {Key}. Proceeding without idempotency", redisKey);
            }

            await next(context).ConfigureAwait(false);
            return;
        }

        // Capture response
        var originalBodyStream = context.Response.Body;
        using var memoryStream = new MemoryStream();
        context.Response.Body = memoryStream;

        try
        {
            await next(context).ConfigureAwait(false);

            context.Response.Body = originalBodyStream;
            memoryStream.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(memoryStream);
            var responseBody = await reader.ReadToEndAsync(context.RequestAborted).ConfigureAwait(false);

            // Only cache successful responses
            if (context.Response.StatusCode is >= 200 and < 300)
            {
                var completedCache = new IdempotencyCacheResponse
                {
                    Status = "Completed",
                    StatusCode = context.Response.StatusCode,
                    ContentType = context.Response.ContentType ?? JsonApiMapper.ContentType,
                    ResponseBody = responseBody
                };

                // Store completed response for 1, best-effort
                try
                {
                    await redisService.SetAsync(redisKey, completedCache, TimeSpan.FromHours(1), CancellationToken.None).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    if (logger.IsEnabled(LogLevel.Warning))
                    {
                        logger.LogWarning(ex, "Redis unavailable when caching completed response for key {Key}", redisKey);
                    }
                }
            }
            else
            {
                // Remove processing lock on business/validation failure, best-effort
                try
                {
                    await redisService.RemoveAsync(redisKey, CancellationToken.None).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    if (logger.IsEnabled(LogLevel.Warning))
                    {
                        logger.LogWarning(ex, "Redis unavailable when removing processing key {Key}", redisKey);
                    }
                }
            }

            memoryStream.Seek(0, SeekOrigin.Begin);
            await memoryStream.CopyToAsync(originalBodyStream, context.RequestAborted).ConfigureAwait(false);
        }
        catch (Exception)
        {
            context.Response.Body = originalBodyStream;
            try
            {
                await redisService.RemoveAsync(redisKey, CancellationToken.None).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                if (logger.IsEnabled(LogLevel.Warning))
                {
                    logger.LogWarning(ex, "Redis unavailable when cleaning up key {Key} after error", redisKey);
                }
            }

            throw;
        }
    }
}
