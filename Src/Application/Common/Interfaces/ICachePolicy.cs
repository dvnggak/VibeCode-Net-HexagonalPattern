// ------------------------------------------------------------------------------------
// ICachePolicy.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Linq;
using MediatR;

namespace MsCbm.Application.Common.Interfaces;

/// <summary>
/// Interface of cache policy implementation.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface ICachePolicy<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Gets the cache sliding expiration for the value.
    /// </summary>
    public DateTime? AbsoluteExpiration => null;

    /// <summary>
    /// Gets the cache sliding expiration for the value.
    /// </summary>
    public TimeSpan? AbsoluteExpirationRelativeToNow => TimeSpan.FromMinutes(5);

    /// <summary>
    /// Gets the cache absolute expiration relative to now for the value.
    /// </summary>
    public TimeSpan? SlidingExpiration => TimeSpan.FromSeconds(30);

    /// <summary>Gets a cache key.</summary>
    /// <param name="request">A requested value.</param>
    /// <returns>Cache Key</returns>
    string GetCacheKey(TRequest request)
    {
        var value = new { request };
        var props = value.request.GetType()
            .GetProperties()
            .Select(x => $"{x.Name}:{x.GetValue(value.request, null)}");

        return $"{typeof(TRequest).FullName}{{{string.Join(",", props)}}}";
    }
}