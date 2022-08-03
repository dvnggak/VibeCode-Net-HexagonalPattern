// ------------------------------------------------------------------------------------
// FallbackPolicyBehavior.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using Polly;

namespace MsCbm.Application.Common.Behaviours;

/// <summary>
/// Applies a fallback policy on the MediatR request.
/// Apply this attribute to the MediatR <see cref="IRequest"/> class (not on the handler).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class FallbackPolicyAttribute : Attribute
{
    private object _fallbackResponse;

    /// <summary>
    /// Gets or sets fall back response.
    /// </summary>
    public object FallbackResponse
    {
        get => _fallbackResponse;
        set
        {
            _fallbackResponse = value ??
                throw new ArgumentException("Fallback response must not be null.", nameof(value));
        }
    }
}

/// <summary>
/// Wraps request handler execution of requests decorated with the <see cref="FallbackPolicyAttribute"/>
/// inside a policy to handle transient failures and retry the execution.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class FallbackPolicyBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<FallbackPolicyBehavior<TRequest, TResponse>> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="FallbackPolicyBehavior{TRequest, TResponse}"/> class.
    /// </summary>
    /// <param name="logger"></param>
    public FallbackPolicyBehavior(ILogger<FallbackPolicyBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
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
        var fallbackAttr = typeof(TRequest).GetCustomAttribute<FallbackPolicyAttribute>();

        if (fallbackAttr == null)
            return await next();

        var requestName = typeof(TRequest).Name;

        return await Policy<TResponse>
            .Handle<Exception>()
            .FallbackAsync((TResponse)fallbackAttr.FallbackResponse, async (_, _) =>
            {
                _logger.LogInformation("Falling back response for request {name}", requestName);
            })
            .ExecuteAsync(() => next());
    }
}