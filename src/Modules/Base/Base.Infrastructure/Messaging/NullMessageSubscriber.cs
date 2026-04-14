// -----------------------------------------------------------------------------------
// Filename: NullMessageSubscriber.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Modules.Base.Infrastructure.Messaging;

/// <summary>
/// A no-op implementation of <see cref="IMessageSubscriber"/> used when messaging is disabled.
/// </summary>
public sealed class NullMessageSubscriber : IMessageSubscriber
{
    /// <inheritdoc />
    public Task SubscribeAsync<T>(
        string connectionName,
        Func<CloudEvent<T>, CancellationToken, Task> handler,
        CancellationToken cancellationToken = default)
        where T : class
    {
        return Task.CompletedTask;
    }
}
