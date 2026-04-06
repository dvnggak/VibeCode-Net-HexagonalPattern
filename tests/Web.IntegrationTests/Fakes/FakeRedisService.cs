// -----------------------------------------------------------------------------------
// Filename: FakeRedisService.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Collections.Concurrent;
using System.Text.Json;
using NetCa.Modules.Base.Application.Common.Interfaces;

namespace Web.IntegrationTests.Fakes;

/// <summary>
/// In-memory implementation of <see cref="IRedisService"/> for integration tests.
/// Uses a <see cref="ConcurrentDictionary{TKey, TValue}"/> to simulate Redis cache
/// operations without requiring a running Redis instance or Docker.
/// </summary>
public class FakeRedisService : IRedisService
{
    private readonly ConcurrentDictionary<string, byte[]> _cache = new();

    /// <inheritdoc/>
    public Task<string?> GetAsync(string key, CancellationToken cancellationToken = default)
    {
        return _cache.TryGetValue(key, out var bytes) ? Task.FromResult<string?>(System.Text.Encoding.UTF8.GetString(bytes)) : Task.FromResult<string?>(null);
    }

    /// <inheritdoc/>
    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(key, out var bytes))
        {
            var value = JsonSerializer.Deserialize<T>(bytes);
            return Task.FromResult(value);
        }

        return Task.FromResult<T?>(default);
    }

    /// <inheritdoc/>
    public Task SetAsync(string key, string value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(value);
        _cache[key] = bytes;
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value);
        _cache[key] = bytes;
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<bool> RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_cache.TryRemove(key, out _));
    }

    /// <inheritdoc/>
    public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_cache.ContainsKey(key));
    }
}
