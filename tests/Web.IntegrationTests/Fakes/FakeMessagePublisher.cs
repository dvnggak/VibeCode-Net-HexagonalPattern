// -----------------------------------------------------------------------------------
// Filename: FakeMessagePublisher.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Web.IntegrationTests.Fakes;

/// <summary>
/// Fake implementation of IMessagePublisher for integration testing.
/// </summary>
public sealed class FakeMessagePublisher : IMessagePublisher
{
    private readonly List<object> _publishedMessages = new();

    /// <summary>
    /// Gets the list of published messages.
    /// </summary>
    public IReadOnlyList<object> PublishedMessages => _publishedMessages.AsReadOnly();

    /// <inheritdoc />
    public Task PublishAsync<T>(CloudEvent<T> message, string? connectionName = null, CancellationToken cancellationToken = default)
        where T : class
    {
        _publishedMessages.Add(message);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task PublishBatchAsync<T>(IEnumerable<CloudEvent<T>> messages, string? connectionName = null, CancellationToken cancellationToken = default)
        where T : class
    {
        _publishedMessages.AddRange(messages);
        return Task.CompletedTask;
    }
}
