// ------------------------------------------------------------------------------------
// DomainEventService.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using MsCbm.Domain.Common;

namespace MsCbm.Infrastructure.Services;

/// <summary>
/// DomainEventService
/// </summary>
public class DomainEventService : IDomainEventService
{
    private readonly ILogger<DomainEventService> _logger;
    private readonly IPublisher _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainEventService"/> class.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="mediator"></param>
    public DomainEventService(ILogger<DomainEventService> logger, IPublisher mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    /// <summary>
    /// Publish
    /// </summary>
    /// <param name="domainEvent"></param>
    /// <returns></returns>
    public async Task Publish(DomainEvent domainEvent)
    {
        _logger.LogInformation("Publishing domain event. Event - {event}", domainEvent.GetType().Name);
        await _mediator.Publish(GetNotificationCorrespondingToDomainEvent(domainEvent));
    }

    /// <summary>
    /// GetNotificationCorrespondingToDomainEvent
    /// </summary>
    /// <param name="domainEvent"></param>
    /// <returns></returns>
    private static INotification GetNotificationCorrespondingToDomainEvent(DomainEvent domainEvent)
    {
        return (INotification)Activator
            .CreateInstance(typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType()), domainEvent);
    }
}