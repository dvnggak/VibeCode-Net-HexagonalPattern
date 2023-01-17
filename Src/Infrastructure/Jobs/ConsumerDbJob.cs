using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MsCbm.Application.Common.Extensions;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using MsCbm.Domain.Entities;
using MsCbm.Domain.Enums;
using Polly.Bulkhead;
using Polly.CircuitBreaker;
using Polly.RateLimit;
using Quartz;
using Z.EntityFramework.Plus;

namespace MsCbm.Infrastructure.Jobs;

/// <summary>
/// ConsumerDbJob
/// </summary>
[DisallowConcurrentExecution]
public class ConsumerDbJob : IJob
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly AppSetting _appSetting;
    private readonly IMapper _mapper;
    private readonly ILogger<ConsumerDbJob> _logger;
    private readonly int _numberOfMessage;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConsumerDbJob"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory"></param>
    /// <param name="appSetting"></param>
    /// <param name="mapper"></param>
    /// <param name="logger"></param>
    public ConsumerDbJob(
        IServiceScopeFactory serviceScopeFactory,
        AppSetting appSetting,
        IMapper mapper,
        ILogger<ConsumerDbJob> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _appSetting = appSetting;
        _mapper = mapper;
        _logger = logger;

        _numberOfMessage = _appSetting.Messaging.Configuration.MessageToProcess;
    }

    /// <summary>
    /// Execute
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task Execute(IJobExecutionContext context)
    {
        var dataMap = context.JobDetail.JobDataMap;
        var topicName = !dataMap.IsEmpty ? dataMap["parameter"] as string : string.Empty;

        if (!Constants.ConsumerJobList.ContainsKey(topicName))
            return;

        var topicData = Constants.ConsumerJobList[topicName];
        var topic = _appSetting.GetTopicValue(topicData.Item1, topicName);

        _logger.LogInformation("Process consume message from database with topic '{topic}'", topic);

        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

            var tasks = new List<Task>();
            byte[] status = { (byte)ProcessStatus.Incoming, (byte)ProcessStatus.Process };

            var messages = await db.RecievedKafkaMessages
                .Where(x => x.Topic.ToLower().Equals(topic.NullSafeToLower()) &&
                    status.Contains((byte)x.Status))
                .OrderByDescending(x => x.Status)
                .ThenBy(x => x.TimeIn)
                .Take(_numberOfMessage)
                .AsNoTracking()
                .ToListAsync(context.CancellationToken);

            if (messages.Count != 0)
            {
                if (topicData.Item2)
                {
                    tasks.AddRange(messages.Select(async message =>
                        await ProcessMessage(topicName, message, context.CancellationToken)));
                }
                else
                {
                    foreach (var message in messages)
                        await ProcessMessage(topicName, message, context.CancellationToken);
                }

                await Task.WhenAll(tasks);
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error when processing message from database with topic '{topic}': {message}", topic, e.Message);
        }

        _logger.LogInformation("Success Consume message from database with topic '{topic}'", topic);
    }

    /// <summary>
    /// ProcessMessage
    /// </summary>
    /// <param name="topicName"></param>
    /// <param name="message"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task ProcessMessage(string topicName, RecievedKafkaMessages message, CancellationToken cancellationToken)
    {
        var stopWatch = new Stopwatch();
        stopWatch.Start();

        _logger.LogDebug("Process message from database");

        using var scope = _serviceScopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        using var scopeMediator = _serviceScopeFactory.CreateScope();
        var mediator = scopeMediator.ServiceProvider.GetRequiredService<IMediator>();

        message.Status = (byte)ProcessStatus.Process;
        message.TimeProcess = DateTime.UtcNow;

        await db.RecievedKafkaMessages
            .Where(x => x.Id.Equals(message.Id))
            .UpdateAsync(
                x => new RecievedKafkaMessages
                {
                    Status = message.Status,
                    TimeProcess = message.TimeProcess
                },
                cancellationToken);

        try
        {
            switch (topicName)
            {
                default:
                    await Task.Delay(0);
                    break;
            }

            message.Status = (byte)ProcessStatus.Succeed;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error when processing message from database: {message}", e.Message);

            message.Error = $"{DateTime.UtcNow} | {e.Message}";
            message.InnerMessage = e.InnerException?.Message;
            message.StackTrace = e.StackTrace;

            switch (e)
            {
                case BrokenCircuitException:
                case BulkheadRejectedException:
                case RateLimitRejectedException:
                    break;
                default:
                    message.Status = (byte)ProcessStatus.Failed;
                    break;
            }
        }

        message.TimeFinish = message.Status == (byte)ProcessStatus.Process ? null : DateTime.UtcNow;

        await db.RecievedKafkaMessages
            .Where(x => x.Id.Equals(message.Id))
            .UpdateAsync(
                x => new RecievedKafkaMessages
                {
                    Status = message.Status,
                    Error = message.Error,
                    InnerMessage = message.InnerMessage,
                    StackTrace = message.StackTrace,
                    TimeFinish = message.TimeFinish
                },
                cancellationToken);

        _logger.LogInformation("Process message from database success with topic '{topicName}' ({elapsed}ms)", topicName, stopWatch.Elapsed.TotalMilliseconds);

        stopWatch.Stop();
    }
}