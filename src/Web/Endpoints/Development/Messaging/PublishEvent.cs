// -----------------------------------------------------------------------------------
// Filename: PublishEvent.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Web.Endpoints.Development.Messaging;

/// <summary>
/// Request for publishing a development event.
/// </summary>
public record PublishEventRequest
{
    /// <summary>
    /// Gets the connection name (optional).
    /// </summary>
    public string? ConnectionName { get; init; }

    /// <summary>
    /// Gets the event type.
    /// </summary>
    public string EventType { get; init; } = "DevelopmentEvent";

    /// <summary>
    /// Gets the payload.
    /// </summary>
    public object Payload { get; init; } = new { Message = "Hello World" };
}

/// <summary>
/// Endpoint for manually triggering event publishing in development.
/// </summary>
public sealed class PublishEvent : Endpoint<PublishEventRequest>
{
    private readonly IMessagePublisher _publisher;

    /// <summary>
    /// Initializes a new instance of the <see cref="PublishEvent"/> class.
    /// </summary>
    /// <param name="publisher">The message publisher.</param>
    public PublishEvent(IMessagePublisher publisher)
    {
        _publisher = publisher;
    }

    /// <inheritdoc />
    public override void Configure()
    {
        Post("messaging/publish");
        Group<DevelopmentGroup>();
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Triggers a message publish to Event Hub (Development only)";
            s.Description = "Publishes a CloudEvent-wrapped message to the configured Azure Event Hub.";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(PublishEventRequest req, CancellationToken ct)
    {
        var cloudEvent = new CloudEvent<object>
        {
            Type = req.EventType,
            Data = req.Payload,
            Source = "netca/web/development"
        };

        await _publisher.PublishAsync(cloudEvent, req.ConnectionName, ct).ConfigureAwait(false);

        await Send.ResultAsync(TypedResults.Ok(new { Status = "Published", EventId = cloudEvent.Id, Connection = req.ConnectionName ?? "Default" })).ConfigureAwait(false);
    }
}
