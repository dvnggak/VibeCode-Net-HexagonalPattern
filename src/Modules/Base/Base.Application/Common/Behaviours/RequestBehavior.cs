// -----------------------------------------------------------------------------------
// Filename: RequestBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// FastEndpoints RequestBehavior
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public sealed class RequestBehavior<TCommand, TResult>()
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
        var requestType = typeof(TCommand).Name;

        if (!requestType.EndsWith("Command", StringComparison.OrdinalIgnoreCase) &&
            !requestType.EndsWith("Query", StringComparison.OrdinalIgnoreCase))
        {
            // Throw exception if the request is not Command or Query type.
            // Using standard ArgumentException as ThrowException is removed.
            throw new ArgumentException("The request is not the Command or Query type", nameof(command));
        }

        return await next().ConfigureAwait(false);
    }
}
