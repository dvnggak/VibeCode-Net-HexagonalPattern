// -----------------------------------------------------------------------------------
// Filename: NullMessagePublisher.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Modules.Base.Infrastructure.Messaging;

/// <summary>
/// A no-op implementation of <see cref="IMessagePublisher"/> used when messaging is disabled.
/// </summary>
public sealed class NullMessagePublisher : IMessagePublisher
{
    /// <inheritdoc />
    public Task PublishAsync<T>(CloudEvent<T> message, string? connectionName = null, CancellationToken cancellationToken = default)
        where T : class
    {
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task PublishBatchAsync<T>(IEnumerable<CloudEvent<T>> messages, string? connectionName = null, CancellationToken cancellationToken = default)
        where T : class
    {
        return Task.CompletedTask;
    }
}
