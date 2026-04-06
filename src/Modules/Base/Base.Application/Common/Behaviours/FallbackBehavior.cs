// -----------------------------------------------------------------------------------
// Filename: FallbackBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Interfaces;
using Polly;

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// FastEndpoints command middleware that provides a fallback response when the primary
/// command handler throws an exception.
/// Register an <see cref="IFallbackHandler{TCommand, TResult}"/> in DI to activate this behavior.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class FallbackBehavior<TCommand, TResult>(
    IEnumerable<IFallbackHandler<TCommand, TResult>> fallbackHandlers,
    ILogger<FallbackBehavior<TCommand, TResult>> logger,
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

        var fallbackHandler = fallbackHandlers.FirstOrDefault();

        if (fallbackHandler == null)
        {
            return await next().ConfigureAwait(false);
        }

        var commandName = typeof(TCommand).Name;

        return await Policy<TResult>
            .Handle<Exception>()
            .FallbackAsync(
                async (cancellationToken) =>
                {
                    logger.LogInformation("Falling back response for command {Name}", commandName);

                    return await fallbackHandler
                        .HandleFallback(command, cancellationToken)
                        .ConfigureAwait(false);
                }
            )
            .ExecuteAsync(() => next())
            .ConfigureAwait(false);
    }
}
