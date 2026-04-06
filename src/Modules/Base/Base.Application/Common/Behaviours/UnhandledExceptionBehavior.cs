// -----------------------------------------------------------------------------------
// Filename: UnhandledExceptionBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// FastEndpoints UnhandledExceptionBehavior
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public sealed class UnhandledExceptionBehavior<TCommand, TResult>(
    ILogger<TCommand> logger,
    AppSetting appSetting)
    : ICommandMiddleware<TCommand, TResult>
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
        try
        {
            return await next().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.LogError(
                    ex,
                    "{Namespace} Command: Unhandled Exception for {Name} {@Command}",
                    appSetting.App.Namespace,
                    typeof(TCommand).Name,
                    command);
            }

            throw;
        }
    }
}
