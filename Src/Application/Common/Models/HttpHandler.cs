// ------------------------------------------------------------------------------------
// HttpHandler.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Polly;
using Polly.CircuitBreaker;

namespace MsCbm.Application.Common.Models;

/// <summary>
/// HttpHandler
/// </summary>
public class HttpHandler : DelegatingHandler
{
    private readonly AsyncCircuitBreakerPolicy<HttpResponseMessage> _circuitBreaker;

    /// <summary>
    /// Gets or sets a value indicating whether UsingCircuitBreaker
    /// </summary>
    /// <value></value>
    public bool UsingCircuitBreaker { get; set; }

    /// <summary>
    /// Gets or sets the amount of times to exception allowed the execution.
    /// Defaults to 3 times.
    /// </summary>
    /// <value></value>
    public int ExceptionAllowed { get; set; } = 3;

    /// <summary>
    /// Gets or sets the duration of break in seconds.
    /// Defaults to 30 seconds.
    /// </summary>
    /// <value></value>
    public int DurationOfBreak { get; set; } = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="HttpHandler"/> class.
    /// </summary>
    /// <param name="innerHandler"></param>
    public HttpHandler(HttpMessageHandler innerHandler)
        : base(innerHandler)
    {
        _circuitBreaker = Polly.Policy
            .HandleResult<HttpResponseMessage>(r => r.StatusCode == HttpStatusCode.InternalServerError)
            .Or<Exception>()
            .CircuitBreakerAsync(ExceptionAllowed, TimeSpan.FromSeconds(DurationOfBreak));
    }

    /// <summary>
    /// SendAsync
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return UsingCircuitBreaker ? await _circuitBreaker.ExecuteAsync(() => base.SendAsync(request, cancellationToken)) :
            await base.SendAsync(request, cancellationToken);
    }
}