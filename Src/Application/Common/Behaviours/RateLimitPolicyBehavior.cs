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
    private int _numberOfAllowedExecutions = 20;
    private int _duration = 5;

    /// <summary>
    /// Gets or sets the amount of times execution allowed per duration.
    /// Defaults to 3 times.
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
    /// Defaults to 30 seconds.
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
    private AsyncRateLimitPolicy _rateLimit;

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

        if (rateLimitAttr == null)
            return await next();

        _rateLimit ??= Policy.RateLimitAsync(
            rateLimitAttr.NumberOfAllowedExecutions,
            TimeSpan.FromSeconds(rateLimitAttr.Duration));

        return await _rateLimit.ExecuteAsync(() => next());
    }
}