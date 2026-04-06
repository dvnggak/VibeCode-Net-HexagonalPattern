// -----------------------------------------------------------------------------------
// Filename: RateLimitPolicyBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Reflection;
using Polly.RateLimit;

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// Applies a rate limit policy on the FastEndpoints command.
/// Apply this attribute to the command class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class RateLimitPolicyAttribute : System.Attribute
{
    private int _numberOfAllowedExecutions = 100;
    private int _durationLimit = 1;
    private int _burst = 1;

    /// <summary>
    /// Gets or sets a value indicating whether gets or sets to enabling/disabling policy.
    /// Defaults to true.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the amount of times execution allowed per duration.
    /// Defaults to 100 times.
    /// </summary>
    public int NumberOfAllowedExecutions
    {
        get => _numberOfAllowedExecutions;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException(
                    "Number Of Executions must be higher than 1.",
                    nameof(value)
                );
            }

            _numberOfAllowedExecutions = value;
        }
    }

    /// <summary>
    /// Gets or sets the duration limit in seconds.
    /// Defaults to 1 second.
    /// </summary>
    public int DurationLimit
    {
        get => _durationLimit;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException(
                    "Duration limit must be higher than 1 second.",
                    nameof(value)
                );
            }

            _durationLimit = value;
        }
    }

    /// <summary>
    /// Gets or sets the burst.
    /// Defaults to 1.
    /// </summary>
    public int Burst
    {
        get => _burst;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException("Burst value must be higher than 1.", nameof(value));
            }

            _burst = value;
        }
    }
}

/// <summary>
/// FastEndpoints command middleware that wraps execution inside a Polly rate limit policy.
/// Decorated commands use <see cref="RateLimitPolicyAttribute"/>; otherwise falls back to
/// global <see cref="AppSetting.ResiliencyPolicy"/> configuration.
/// Only active in production environment.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class RateLimitPolicyBehavior<TCommand, TResult>(
    AppSetting appSetting,
    IHostEnvironment environment
) : ICommandMiddleware<TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    private readonly Models.RateLimitPolicy _rateLimitConfig = appSetting.ResiliencyPolicy.RateLimit;

    private AsyncRateLimitPolicy<TResult>? _rateLimit;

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
        if (environment.EnvironmentName.Equals(EnvironmentConstants.NameTest, StringComparison.OrdinalIgnoreCase)
            || !environment.EnvironmentName.Equals(EnvironmentConstants.NameProduction, StringComparison.OrdinalIgnoreCase))
        {
            return await next().ConfigureAwait(false);
        }

        var attr = typeof(TCommand).GetCustomAttribute<RateLimitPolicyAttribute>();

        if ((attr != null && !attr.Enabled) || (attr == null && !_rateLimitConfig.Enabled))
        {
            return await next().ConfigureAwait(false);
        }

        _rateLimit ??= Polly.Policy.RateLimitAsync<TResult>(
            attr?.NumberOfAllowedExecutions ?? _rateLimitConfig.NumberOfAllowedExecutions,
            TimeSpan.FromSeconds(attr?.DurationLimit ?? _rateLimitConfig.DurationLimit),
            attr?.Burst ?? _rateLimitConfig.Burst
        );

        return await _rateLimit.ExecuteAsync(() => next()).ConfigureAwait(false);
    }
}
