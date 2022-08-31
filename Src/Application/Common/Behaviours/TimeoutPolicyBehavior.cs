// ------------------------------------------------------------------------------------
// RetryPolicyBehavior.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MsCbm.Application.Common.Models;
using Polly.Timeout;

namespace MsCbm.Application.Common.Behaviours;

/// <summary>
/// Applies a timeout policy on the MediatR request.
/// Apply this attribute to the MediatR <see cref="IRequest"/> class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class TimeoutPolicyAttribute : Attribute
{
    private int _timeoutDuration = 180;

    /// <summary>
    /// Gets or sets the timeout duration of the execution.
    /// Defaults to 180 seconds.
    /// </summary>
    public int TimeoutDuration
    {
        get => _timeoutDuration;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException("Timeout duration must be higher than 1 seconds.", nameof(value));
            }

            _timeoutDuration = value;
        }
    }
}

/// <summary>
/// Wraps request handler execution of requests decorated with the <see cref="TimeoutPolicyAttribute"/>
/// inside a policy to handle transient timeout policy of the execution.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class TimeoutPolicyBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly AppSetting _appSetting;

    private AsyncTimeoutPolicy<TResponse> _timeOut;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeoutPolicyBehavior{TRequest, TResponse}"/> class.
    /// </summary>
    /// <param name="appSetting"></param>
    public TimeoutPolicyBehavior(AppSetting appSetting)
    {
        _appSetting = appSetting;
    }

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
        var timeoutAttr = typeof(TRequest).GetCustomAttribute<TimeoutPolicyAttribute>();

        _timeOut ??= Polly.Policy.TimeoutAsync<TResponse>(
            timeoutAttr?.TimeoutDuration ?? _appSetting.ResiliencyPolicy.TimeoutDuration,
            TimeoutStrategy.Pessimistic);

        return await _timeOut.ExecuteAsync(() => next());
    }
}