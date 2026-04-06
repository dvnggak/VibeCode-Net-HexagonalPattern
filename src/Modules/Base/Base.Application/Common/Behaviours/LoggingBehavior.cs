// -----------------------------------------------------------------------------------
// Filename: LoggingBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// LoggingBehavior
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class LoggingBehavior<TCommand, TResult> : ICommandMiddleware<TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    private readonly ILogger<LoggingBehavior<TCommand, TResult>> _logger;
    private readonly AppSetting _appSetting;

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggingBehavior{TCommand, TResult}"/> class.
    /// Command/Query logging behavior
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="appSetting"></param>
    public LoggingBehavior(
        ILogger<LoggingBehavior<TCommand, TResult>> logger,
        AppSetting appSetting)
    {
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
        var requestName = typeof(TCommand).Name;

        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug(
                "{Namespace} Request: {Name} {@Request}",
                _appSetting.App.Namespace,
                requestName,
                command);
        }

        var response = await next().ConfigureAwait(false);

        if (_logger.IsEnabled(LogLevel.Debug) && requestName.EndsWith("Query", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogDebug(
                "{Namespace} Response: {Name} {@Response}",
                _appSetting.App.Namespace,
                requestName,
                response);
        }

        return response;
    }
}
