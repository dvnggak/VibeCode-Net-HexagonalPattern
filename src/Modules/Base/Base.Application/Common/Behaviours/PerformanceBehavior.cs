// -----------------------------------------------------------------------------------
// Filename: PerformanceBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Diagnostics;

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// FastEndpoints PerformanceBehavior
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class PerformanceBehavior<TCommand, TResult> : ICommandMiddleware<TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    private readonly Stopwatch _timer;
    private readonly ILogger<PerformanceBehavior<TCommand, TResult>> _logger;
    private readonly AppSetting _appSetting;

    /// <summary>
    /// Initializes a new instance of the <see cref="PerformanceBehavior{TCommand, TResult}"/> class.
    /// Constructor
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="appSetting"></param>
    public PerformanceBehavior(
        ILogger<PerformanceBehavior<TCommand, TResult>> logger,
        AppSetting appSetting)
    {
        _timer = new Stopwatch();
        _logger = logger;
        _appSetting = appSetting;
    }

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
        _timer.Start();

        var response = await next().ConfigureAwait(false);

        _timer.Stop();
        var elapsedMilliseconds = _timer.ElapsedMilliseconds;

        if (elapsedMilliseconds <= _appSetting.RequestPerformanceInMs)
        {
            return response;
        }

        var requestName = typeof(TCommand).Name;

        if (_logger.IsEnabled(LogLevel.Warning))
        {
            _logger.LogWarning(
                "NetCa Long Running Request: {Name} ({ElapsedMilliseconds} ms) {@Request}", requestName, elapsedMilliseconds, command);
        }

        return response;
    }
}
