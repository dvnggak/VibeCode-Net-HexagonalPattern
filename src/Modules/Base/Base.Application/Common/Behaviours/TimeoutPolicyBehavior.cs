// -----------------------------------------------------------------------------------
// Filename: TimeoutPolicyBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Reflection;
using Polly.Timeout;
using TimeoutPolicy = NetCa.Modules.Base.Application.Common.Models.TimeoutPolicy;

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// Applies a timeout policy on the FastEndpoints command.
/// Apply this attribute to the command class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class TimeoutPolicyAttribute : System.Attribute
{
    private int _duration = 180;

    /// <summary>
    /// Gets or sets a value indicating whether gets or sets to enabling/disabling policy.
    /// Defaults to true.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the timeout duration in seconds.
    /// Defaults to 180 seconds.
    /// </summary>
    public int Duration
    {
        get => _duration;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException(
                    "Duration must be higher than 1 seconds.",
                    nameof(value)
                );
            }

            _duration = value;
        }
    }
}

/// <summary>
/// FastEndpoints command middleware that wraps execution inside a Polly timeout policy.
/// Decorated commands use <see cref="TimeoutPolicyAttribute"/>; otherwise falls back to
/// global <see cref="AppSetting.ResiliencyPolicy"/> configuration.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class TimeoutPolicyBehavior<TCommand, TResult>(
    ILogger<TimeoutPolicyBehavior<TCommand, TResult>> logger,
    AppSetting appSetting,
    IHostEnvironment environment
) : ICommandMiddleware<TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    private readonly TimeoutPolicy _timeoutConfig = appSetting.ResiliencyPolicy.Timeout;
    private readonly string _commandName = typeof(TCommand).Name;

    private AsyncTimeoutPolicy<TResult>? _timeout;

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

        var attr = typeof(TCommand).GetCustomAttribute<TimeoutPolicyAttribute>();

        if ((attr != null && !attr.Enabled) || (attr == null && !_timeoutConfig.Enabled))
        {
            return await next().ConfigureAwait(false);
        }

        _timeout ??= Polly.Policy.TimeoutAsync<TResult>(
            attr?.Duration ?? _timeoutConfig.Duration,
            TimeoutStrategy.Pessimistic,
            (_, _, _, _) =>
            {
                logger.LogInformation("Timeout reached for command {Name}", _commandName);
                return Task.CompletedTask;
            }
        );

        return await _timeout.ExecuteAsync(() => next()).ConfigureAwait(false);
    }
}
