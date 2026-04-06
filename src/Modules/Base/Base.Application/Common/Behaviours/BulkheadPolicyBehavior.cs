// -----------------------------------------------------------------------------------
// Filename: BulkheadPolicyBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Reflection;
using Polly.Bulkhead;

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// Applies a bulkhead policy on the FastEndpoints command.
/// Apply this attribute to the command class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class BulkheadPolicyAttribute : System.Attribute
{
    private int _maxParallelization = 100;
    private int _maxQueuingActions = 20;

    /// <summary>
    /// Gets or sets a value indicating whether gets or sets to enabling/disabling policy.
    /// Defaults to true.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the max parallelization.
    /// Defaults to 100 parallel.
    /// </summary>
    public int MaxParallelization
    {
        get => _maxParallelization;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException(
                    "Max parallelization count must be higher than 1.",
                    nameof(value)
                );
            }

            _maxParallelization = value;
        }
    }

    /// <summary>
    /// Gets or sets the max queuing actions.
    /// Defaults to 20 queues.
    /// </summary>
    public int MaxQueuingActions
    {
        get => _maxQueuingActions;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException(
                    "Max queuing actions count must be higher than 1.",
                    nameof(value)
                );
            }

            _maxQueuingActions = value;
        }
    }
}

/// <summary>
/// FastEndpoints command middleware that wraps execution inside a Polly bulkhead policy.
/// Decorated commands use <see cref="BulkheadPolicyAttribute"/>; otherwise falls back to
/// global <see cref="AppSetting.ResiliencyPolicy"/> configuration.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class BulkheadPolicyBehavior<TCommand, TResult>(
    ILogger<BulkheadPolicyBehavior<TCommand, TResult>> logger,
    AppSetting appSetting,
    IHostEnvironment environment
) : ICommandMiddleware<TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    private readonly Models.BulkheadPolicy _bulkheadConfig = appSetting.ResiliencyPolicy.Bulkhead;
    private readonly string _commandName = typeof(TCommand).Name;

    private AsyncBulkheadPolicy<TResult>? _bulkhead;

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

        var attr = typeof(TCommand).GetCustomAttribute<BulkheadPolicyAttribute>();

        if ((attr != null && !attr.Enabled) || (attr == null && !_bulkheadConfig.Enabled))
        {
            return await next().ConfigureAwait(false);
        }

        _bulkhead ??= Polly.Policy.BulkheadAsync<TResult>(
            attr?.MaxParallelization ?? _bulkheadConfig.MaxParallelization,
            attr?.MaxQueuingActions ?? _bulkheadConfig.MaxQueuingActions,
            _ =>
            {
                logger.LogInformation(
                    "Bulkhead limit reached for command {Name}", _commandName);
                return Task.CompletedTask;
            }
        );

        return await _bulkhead.ExecuteAsync(() => next()).ConfigureAwait(false);
    }
}
