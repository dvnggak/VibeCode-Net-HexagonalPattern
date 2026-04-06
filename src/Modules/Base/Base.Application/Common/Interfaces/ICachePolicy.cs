// -----------------------------------------------------------------------------------
// Filename: ICachePolicy.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Interfaces;

/// <summary>
/// Defines a cache policy for a specific command/query type.
/// Implement this interface and register it in DI to enable caching for a command.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public interface ICachePolicy<in TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    /// <summary>
    /// Gets the sliding expiration for the cache entry.
    /// Return null to use absolute expiration only.
    /// </summary>
    TimeSpan? SlidingExpiration { get; }

    /// <summary>
    /// Gets the absolute expiration for the cache entry.
    /// Return null to use sliding expiration only.
    /// </summary>
    DateTimeOffset? AbsoluteExpiration { get; }

    /// <summary>
    /// Gets the absolute expiration relative to now.
    /// Return null to disable.
    /// </summary>
    TimeSpan? AbsoluteExpirationRelativeToNow { get; }

    /// <summary>
    /// Generates a unique cache key for the given command and current user context.
    /// </summary>
    /// <param name="command">The command/query instance.</param>
    /// <param name="userId">The current user id (may be null for anonymous).</param>
    /// <returns>A unique string cache key.</returns>
    string GetCacheKey(TCommand command, string? userId);
}
