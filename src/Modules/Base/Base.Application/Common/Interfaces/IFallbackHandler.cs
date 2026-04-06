// -----------------------------------------------------------------------------------
// Filename: IFallbackHandler.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Interfaces;

/// <summary>
/// Defines a fallback handler for a specific command/query type.
/// Implement this interface and register it in DI to provide a fallback response
/// when the primary handler throws an exception.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public interface IFallbackHandler<in TCommand, TResult>
    where TCommand : class, ICommand<TResult>
{
    /// <summary>
    /// Handles the fallback when the primary command handler fails.
    /// </summary>
    /// <param name="command">The original command.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>A fallback result.</returns>
    Task<TResult> HandleFallback(TCommand command, CancellationToken cancellationToken);
}
