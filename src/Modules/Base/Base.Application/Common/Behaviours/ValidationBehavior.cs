// -----------------------------------------------------------------------------------
// Filename: ValidationBehavior.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Behaviours;

/// <summary>
/// FastEndpoints ValidationBehavior
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class ValidationBehavior<TCommand, TResult>(
    IEnumerable<IValidator<TCommand>> validators)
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
        if (!validators.Any())
        {
            return await next().ConfigureAwait(false);
        }

        var context = new FluentValidation.ValidationContext<TCommand>(command);

        var validationResults = await Task
            .WhenAll(validators.Select(v => v.ValidateAsync(context, ct))).ConfigureAwait(false);

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            throw new Exceptions.ValidationException(failures);
        }

        return await next().ConfigureAwait(false);
    }
}
