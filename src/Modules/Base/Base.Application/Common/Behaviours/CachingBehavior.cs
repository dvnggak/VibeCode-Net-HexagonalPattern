// -----------------------------------------------------------------------------------
// Filename: CachingBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using NetCa.Modules.Base.Application.Common.Identity;
using NetCa.Modules.Base.Application.Common.Interfaces;

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// FastEndpoints command middleware that caches command results using <see cref="IDistributedCache"/>.
/// Register an <see cref="ICachePolicy{TCommand, TResult}"/> in DI to activate caching for a command.
/// Uses <see cref="ICurrentUser"/> to scope cache keys per user.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class CachingBehavior<TCommand, TResult>(
    IDistributedCache cache,
    ICurrentUser currentUser,
    ILogger<CachingBehavior<TCommand, TResult>> logger,
    IEnumerable<ICachePolicy<TCommand, TResult>> cachePolicies,
    IHostEnvironment environment,
    AppSetting appSetting
) : ICommandMiddleware<TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    /// <summary>
    /// ExecuteAsync
    /// </summary>
    /// <param name="command"></param>
    /// <param name="next"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<TResult> ExecuteAsync(
        TCommand command,
        CommandDelegate<TResult> next,
        CancellationToken ct)
    {
        if (environment.EnvironmentName.Equals(EnvironmentConstants.NameTest, StringComparison.OrdinalIgnoreCase))
        {
            return await next().ConfigureAwait(false);
        }

        var cachePolicy = cachePolicies.FirstOrDefault();

        if (cachePolicy == null)
        {
            return await next().ConfigureAwait(false);
        }

        var cacheKey = cachePolicy.GetCacheKey(command, currentUser.UserId);
        var commandName = typeof(TCommand).Name;

        var cachedBytes = await cache.GetAsync(cacheKey, ct).ConfigureAwait(false);

        if (cachedBytes != null)
        {
            var cachedResponse = JsonSerializer.Deserialize<TResult>(cachedBytes);

            if (!Equals(cachedResponse, default(TResult)))
            {
                if (logger.IsEnabled(LogLevel.Debug))
                {
                    logger.LogDebug(
                        "Response retrieved {CommandName} from cache. CacheKey: {CacheKey}",
                        commandName,
                        cacheKey);
                }

                return cachedResponse;
            }
        }

        var response = await next().ConfigureAwait(false);
        if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug(
                "Caching response for {CommandName} with cache key: {CacheKey}",
                commandName,
                cacheKey);
        }

        var options = new DistributedCacheEntryOptions();

        if (cachePolicy.SlidingExpiration.HasValue)
        {
            options.SlidingExpiration = cachePolicy.SlidingExpiration;
        }

        if (cachePolicy.AbsoluteExpiration.HasValue)
        {
            options.AbsoluteExpiration = cachePolicy.AbsoluteExpiration;
        }

        if (cachePolicy.AbsoluteExpirationRelativeToNow.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = cachePolicy.AbsoluteExpirationRelativeToNow;
        }

        if (!cachePolicy.SlidingExpiration.HasValue
            && !cachePolicy.AbsoluteExpiration.HasValue
            && !cachePolicy.AbsoluteExpirationRelativeToNow.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow =
                TimeSpan.FromMinutes(appSetting.RedisServer.DefaultCacheDurationInMinutes);
        }

        var bytes = JsonSerializer.SerializeToUtf8Bytes(response);
        await cache.SetAsync(cacheKey, bytes, options, ct).ConfigureAwait(false);

        return response;
    }
}
