// ------------------------------------------------------------------------------------
// RateLimitPolicyBehavior.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Polly;
using Polly.RateLimit;

namespace MsCbm.Application.Common.Behaviours;

/// <summary>
/// Applies a rate limit policy on the MediatR request.
/// Apply this attribute to the MediatR <see cref="IRequest"/> class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class RateLimitPolicyAttribute : Attribute
{
    private int _numberOfAllowedExecutions = 100;
    private int _duration = 3;

    /// <summary>
    /// Gets or sets the amount of times execution allowed per duration.
    /// Defaults to 100 times.
    /// </summary>
    public int NumberOfAllowedExecutions
    {
        get => _numberOfAllowedExecutions;
        set
        {
            if (value < 1)
                throw new ArgumentException("Number Of Executions must be higher than 1.", nameof(value));

            _numberOfAllowedExecutions = value;
        }
    }

    /// <summary>
    /// Gets or sets the duration in seconds.
    /// Defaults to 3 seconds.
    /// </summary>
    public int Duration
    {
        get => _duration;
        set
        {
            if (value < 1)
                throw new ArgumentException("Duration must be higher than 1 second.", nameof(value));

            _duration = value;
        }
    }
}

/// <summary>
/// Wraps request handler execution of requests decorated with the <see cref="RateLimitPolicyAttribute"/>
/// inside a policy to handle transient rate limit the execution.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class RateLimitPolicyBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private AsyncRateLimitPolicy<TResponse> _rateLimit;

    /// <summary>
    /// Handle
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <param name="next"></param>
    /// <returns></returns>
    public async Task<TResponse> Handle(
        TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        var rateLimitAttr = typeof(TRequest).GetCustomAttribute<RateLimitPolicyAttribute>();

        _rateLimit ??= Policy.RateLimitAsync<TResponse>(
            rateLimitAttr?.NumberOfAllowedExecutions ?? 100,
            TimeSpan.FromSeconds(rateLimitAttr?.Duration ?? 3));

        return await _rateLimit.ExecuteAsync(() => next());
    }
}