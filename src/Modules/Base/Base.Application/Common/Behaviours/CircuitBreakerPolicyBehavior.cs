// -----------------------------------------------------------------------------------
// Filename: CircuitBreakerPolicyBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Reflection;
using Polly;
using Polly.Bulkhead;
using Polly.CircuitBreaker;
using Polly.RateLimit;
using Polly.Timeout;
using ValidationException = NetCa.Modules.Base.Application.Common.Exceptions.ValidationException;

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// Applies a circuit breaker policy on the FastEndpoints command.
/// Apply this attribute to the command class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class CircuitBreakerPolicyAttribute : System.Attribute
{
    private int _exceptionAllowed = 3;
    private int _durationOfBreak = 30;

    /// <summary>
    /// Gets or sets a value indicating whether gets or sets to enabling/disabling policy.
    /// Defaults to true.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the amount of times exception is allowed before breaking.
    /// Defaults to 3 times.
    /// </summary>
    public int ExceptionAllowed
    {
        get => _exceptionAllowed;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException(
                    "ExceptionAllowed must be higher than 1.",
                    nameof(value)
                );
            }

            _exceptionAllowed = value;
        }
    }

    /// <summary>
    /// Gets or sets the duration of break in seconds.
    /// Defaults to 30 seconds.
    /// </summary>
    public int DurationOfBreak
    {
        get => _durationOfBreak;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException(
                    "Duration of break must be higher than 1 second.",
                    nameof(value)
                );
            }

            _durationOfBreak = value;
        }
    }

    /// <summary>
    /// Gets or sets the specific exception type to handle.
    /// When set, only this exception type triggers the circuit breaker.
    /// </summary>
    public Type? HandleType { get; set; }
}

/// <summary>
/// FastEndpoints command middleware that wraps execution inside a Polly circuit breaker policy.
/// Decorated commands use <see cref="CircuitBreakerPolicyAttribute"/>; otherwise falls back to
/// global <see cref="AppSetting.ResiliencyPolicy"/> configuration.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class CircuitBreakerPolicyBehavior<TCommand, TResult>(
    ILogger<CircuitBreakerPolicyBehavior<TCommand, TResult>> logger,
    AppSetting appSetting,
    IHostEnvironment environment
) : ICommandMiddleware<TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    private readonly Models.CircuitBreakerPolicy _circuitBreakerConfig = appSetting.ResiliencyPolicy.CircuitBreaker;
    private readonly string _commandName = typeof(TCommand).Name;

    private AsyncCircuitBreakerPolicy<TResult>? _circuitBreaker;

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

        var attr = typeof(TCommand).GetCustomAttribute<CircuitBreakerPolicyAttribute>();

        if ((attr != null && !attr.Enabled) || (attr == null && !_circuitBreakerConfig.Enabled))
        {
            return await next().ConfigureAwait(false);
        }

        _circuitBreaker ??= Policy<TResult>
            .Handle<Exception>(ex =>
            {
                if (attr?.HandleType != null && ex.GetType() == attr.HandleType)
                {
                    return true;
                }

                return ex switch
                {
                    BulkheadRejectedException
                    or RateLimitRejectedException
                    or TimeoutRejectedException
                    or OperationCanceledException
                    or ValidationException
                    or ForbiddenAccessException => false,
                    _ => true,
                };
            })
            .CircuitBreakerAsync(
                attr?.ExceptionAllowed ?? _circuitBreakerConfig.ExceptionAllowed,
                TimeSpan.FromSeconds(attr?.DurationOfBreak ?? _circuitBreakerConfig.DurationOfBreak),
                OnBreak,
                OnReset
            );

        return await _circuitBreaker.ExecuteAsync(() => next()).ConfigureAwait(false);
    }

    private void OnBreak(DelegateResult<TResult> _, TimeSpan timeSpan)
    {
        logger.LogInformation(
            "Circuit breaker open for command {Name}, reset in {Time} seconds",
            _commandName,
            timeSpan.Seconds);
    }

    private void OnReset()
    {
        logger.LogInformation("Resetting circuit breaker for command {Name}", _commandName);
    }
}
