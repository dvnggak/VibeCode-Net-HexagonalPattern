// -----------------------------------------------------------------------------------
// Filename: RedisService.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models;
using StackExchange.Redis;

namespace NetCa.Modules.Base.Infrastructure.Services.Cache;

/// <summary>
/// Implementation of <see cref="IRedisService"/> using StackExchange.Redis.
/// Handles connection multiplexing, key prefixing, and JSON serialization.
/// </summary>
public class RedisService : IRedisService
{
    private readonly ILogger<RedisService> _logger;
    private readonly AppSetting _appSetting;
    private readonly Lazy<ConnectionMultiplexer> _lazyConnection;
    private readonly JsonSerializerOptions _jsonOptions;

    private ConnectionMultiplexer Connection => _lazyConnection.Value;

    private IDatabase Database => Connection.GetDatabase(_appSetting.RedisServer.DatabaseNumber);

    /// <summary>
    /// Initializes a new instance of the <see cref="RedisService"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="appSetting">Application settings containing Redis configuration.</param>
    public RedisService(ILogger<RedisService> logger, AppSetting appSetting)
    {
        _logger = logger;
        _appSetting = appSetting;

        var redisConfig = _appSetting.RedisServer;

        var options = ConfigurationOptions.Parse(redisConfig.Server);
        options.ConnectRetry = redisConfig.ConnectRetry ?? options.ConnectRetry;
        options.ConnectTimeout = redisConfig.ConnectTimeout ?? options.ConnectTimeout;
        options.AsyncTimeout = redisConfig.OperationTimeout ?? options.AsyncTimeout;
        options.SyncTimeout = redisConfig.OperationTimeout ?? options.SyncTimeout;

        // Reconnect policy
        options.ReconnectRetryPolicy = new ExponentialRetry(redisConfig.DeltaBackOff, redisConfig.MaxDeltaBackOff);

        _lazyConnection = new Lazy<ConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(options));

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };
    }

    private string GenerateKey(string key)
    {
        var instanceName = _appSetting.RedisServer.InstanceName;
        return string.IsNullOrEmpty(instanceName) ? key : $"{instanceName}:{key}";
    }

    /// <inheritdoc/>
    public async Task<string?> GetAsync(string key, CancellationToken cancellationToken = default)
    {
        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("Getting key {Key} from Redis", key);
        }

        var formattedKey = GenerateKey(key);
        var value = await Database.StringGetAsync(formattedKey).ConfigureAwait(false);
        return value.HasValue ? value.ToString() : null;
    }

    /// <inheritdoc/>
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var stringValue = await GetAsync(key, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(stringValue))
        {
            return default;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(stringValue, _jsonOptions);
        }
        catch (JsonException ex)
        {
            if (_logger.IsEnabled(LogLevel.Error))
            {
                _logger.LogError(ex, "Failed to deserialize Redis content for key {Key}", key);
            }

            return default;
        }
    }

    /// <inheritdoc/>
    public async Task SetAsync(string key, string value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
    {
        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("Setting key {Key} to Redis", key);
        }

        var formattedKey = GenerateKey(key);
        var actualExpiry = expiry ?? TimeSpan.FromDays(_appSetting.RedisServer.DefaultExpiryInDays);
        await Database.StringSetAsync(formattedKey, value, actualExpiry).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
    {
        var stringValue = JsonSerializer.Serialize(value, _jsonOptions);
        await SetAsync(key, stringValue, expiry, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<bool> RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("Removing key {Key} from Redis", key);
        }

        var formattedKey = GenerateKey(key);
        return await Database.KeyDeleteAsync(formattedKey).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        var formattedKey = GenerateKey(key);
        return await Database.KeyExistsAsync(formattedKey).ConfigureAwait(false);
    }
}
