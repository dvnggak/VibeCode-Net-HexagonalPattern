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
/// Applies a retry policy on the MediatR request.
/// Apply this attribute to the MediatR <see cref="IRequest"/> class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class TimeoutPolicyAttribute : Attribute
{
    private int _durationOfTimeOut = 180;

    /// <summary>
    /// Gets or sets the amount of times to retry the execution.
    /// Defaults Duration TimeOut.
    /// </summary>
    public int TimeOutCount
    {
        get => _durationOfTimeOut;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException("TimeOut count must be higher than 1.", nameof(value));
            }

            _durationOfTimeOut = value;
        }
    }
}

/// <summary>
/// Wraps request handler execution of requests decorated with the <see cref="TimeoutPolicyAttribute"/>
/// inside a policy to handle transient failures and retry the execution.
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
        var timeOutAttr = typeof(TRequest).GetCustomAttribute<TimeoutPolicyAttribute>();

        _timeOut ??= Polly.Policy.TimeoutAsync<TResponse>(
         timeOutAttr?.TimeOutCount ?? _appSetting.ResiliencyPolicy.DurationOfTimeOut, TimeoutStrategy.Pessimistic);

        return await _timeOut.ExecuteAsync(() => next());
    }
}