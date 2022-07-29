// ------------------------------------------------------------------------------------
// CircuitBreakerPolicyBehavior.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MsCbm.Application.Common.Exceptions;
using Polly;
using Polly.CircuitBreaker;

namespace MsCbm.Application.Common.Behaviours;

/// <summary>
/// Applies a circuit breaker policy on the MediatR request.
/// Apply this attribute to the MediatR <see cref="IRequest"/> class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class CircuitBreakerPolicyAttribute : Attribute
{
    private int _exceptionAllowed = 3;
    private int _durationOfBreak = 30;

    /// <summary>
    /// Gets or sets the amount of times to exception allowed the execution.
    /// Defaults to 3 times.
    /// </summary>
    public int ExceptionAllowed
    {
        get => _exceptionAllowed;
        set
        {
            if (value < 1)
                throw new ArgumentException("ExceptionAllowed must be higher than 1.", nameof(value));

            _exceptionAllowed = value;
        }
    }

    /// <summary>
    /// Gets or sets the duration of break in seconds.
    /// Defaults to 30 seconds.
    /// </summary>
    public int DurationOfBreak
    {
        get => _durationOfBreak;
        set
        {
            if (value < 1)
                throw new ArgumentException("Duration of break must be higher than 1 minute.", nameof(value));

            _durationOfBreak = value;
        }
    }
}

/// <summary>
/// Wraps request handler execution of requests decorated with the <see cref="CircuitBreakerPolicyAttribute"/>
/// inside a policy to handle transient failures and circuit breaker the execution.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class CircuitBreakerPolicyBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private AsyncCircuitBreakerPolicy<TResponse> _circuitBreaker;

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
        var circuitBreakerAttr = typeof(TRequest).GetCustomAttribute<CircuitBreakerPolicyAttribute>();

        _circuitBreaker ??= Policy<TResponse>
            .Handle<Exception>(ex =>
            {
                return ex switch
                {
                    OperationCanceledException or
                    ValidationException or
                    BadRequestException or
                    NotFoundException => false,
                    _ => true,
                };
            })
            .CircuitBreakerAsync(
                circuitBreakerAttr?.ExceptionAllowed ?? 3,
                TimeSpan.FromSeconds(circuitBreakerAttr?.DurationOfBreak ?? 30));

        return await _circuitBreaker.ExecuteAsync(async () => await next());
    }
}