// -----------------------------------------------------------------------------------
// Filename: RetryPolicyBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Reflection;
using Polly;
using Polly.Contrib.WaitAndRetry;
using ValidationException = NetCa.Modules.Base.Application.Common.Exceptions.ValidationException;

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// Applies a retry policy on the FastEndpoints command.
/// Apply this attribute to the command class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class RetryPolicyAttribute : System.Attribute
{
    private int _retryCount = 3;
    private int _sleepDuration = 200;

    /// <summary>
    /// Gets or sets a value indicating whether gets or sets to enabling/disabling policy.
    /// Defaults to true.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the amount of times to retry the execution.
    /// Each retry uses decorrelated jitter backoff.
    /// Defaults to 3 times.
    /// </summary>
    public int RetryCount
    {
        get => _retryCount;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException("Retry count must be higher than 1.", nameof(value));
            }

            _retryCount = value;
        }
    }

    /// <summary>
    /// Gets or sets the median first retry delay in milliseconds.
    /// Defaults to 200 milliseconds.
    /// </summary>
    public int SleepDuration
    {
        get => _sleepDuration;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException(
                    "Sleep duration must be higher than 1ms.",
                    nameof(value)
                );
            }

            _sleepDuration = value;
        }
    }

    /// <summary>
    /// Gets or sets the specific exception type to handle.
    /// When set, only this exception type triggers a retry.
    /// </summary>
    public Type? HandleType { get; set; }
}

/// <summary>
/// FastEndpoints command middleware that wraps execution inside a Polly retry policy.
/// Only active when the command is decorated with <see cref="RetryPolicyAttribute"/>.
/// Uses decorrelated jitter backoff (Polly.Contrib.WaitAndRetry).
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class RetryPolicyBehavior<TCommand, TResult>(
    ILogger<RetryPolicyBehavior<TCommand, TResult>> logger,
    IHostEnvironment environment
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

        var attr = typeof(TCommand).GetCustomAttribute<RetryPolicyAttribute>();

        if (attr == null || !attr.Enabled)
        {
            return await next().ConfigureAwait(false);
        }

        var delay = Backoff.DecorrelatedJitterBackoffV2(
            medianFirstRetryDelay: TimeSpan.FromMilliseconds(attr.SleepDuration),
            retryCount: attr.RetryCount
        );

        var commandName = typeof(TCommand).Name;

        return await Policy<TResult>
            .Handle<Exception>(ex =>
            {
                if (attr.HandleType != null && ex.GetType() == attr.HandleType)
                {
                    return true;
                }

                return ex switch
                {
                    OperationCanceledException
                    or ValidationException
                    or ForbiddenAccessException => false,
                    _ => true,
                };
            })
            .WaitAndRetryAsync(
                delay,
                (_, _) =>
                {
                    logger.LogInformation("Retrying the command {Name}", commandName);
                    return Task.CompletedTask;
                }
            )
            .ExecuteAsync(() => next())
            .ConfigureAwait(false);
    }
}
