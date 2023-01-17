using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MsCbm.Application.Common.Extensions;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using MsCbm.Application.MessageLog.Create;
using MsCbm.Domain.Entities;
using MsCbm.Domain.Enums;
using Polly.Bulkhead;
using Polly.CircuitBreaker;
using Polly.RateLimit;
using Quartz;

namespace MsCbm.Infrastructure.Jobs;

/// <summary>
/// ConsumerRedisJob
/// </summary>
[DisallowConcurrentExecution]
public class ConsumerRedisJob : IJob
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly IMapper _mapper;
    private readonly ILogger<ConsumerRedisJob> _logger;
    private readonly AppSetting _appSetting;
    private readonly IRedisService _redisService;
    private readonly int _numberOfMessage;
    private readonly bool _saveToDb;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConsumerRedisJob"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory"></param>
    /// <param name="mapper"></param>
    /// <param name="logger"></param>
    /// <param name="appSetting"></param>
    /// <param name="redisService"></param>
    public ConsumerRedisJob(
        IServiceScopeFactory serviceScopeFactory,
        IMapper mapper,
        ILogger<ConsumerRedisJob> logger,
        AppSetting appSetting,
        IRedisService redisService)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _mapper = mapper;
        _logger = logger;
        _appSetting = appSetting;
        _redisService = redisService;

        _numberOfMessage = _appSetting.Messaging.Configuration.MessageToProcess;
        _saveToDb = _appSetting.Messaging.Configuration.SaveToDb;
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

        _logger.LogInformation("Process consume message from Redis with topic '{topic}'", topic);

        try
        {
            var tasks = new List<Task>();
            var count = 0;

            do
            {
                if (count >= _numberOfMessage)
                    break;

                try
                {
                    var value = await _redisService.ListLeftPopAsync(Constants.RedisSubKeyConsumeMessage, topic);

                    if (value == null)
                        break;

                    if (topicData.Item2)
                        tasks.Add(PreProcessMessage(topicName, topic, value, context.CancellationToken));
                    else
                        await PreProcessMessage(topicName, topic, value, context.CancellationToken);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Error when processing message from Redis with topic '{topic}': {message}", topic, e.Message);
                    break;
                }

                count++;
            }
            while (!context.CancellationToken.IsCancellationRequested);

            await Task.WhenAll(tasks);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error when processing message from Redis with topic '{topic}': {message}", topic, e.Message);
        }

        _logger.LogInformation("Success Consume message from Redis with topic '{topic}'", topic);
    }

    private async Task PreProcessMessage(string topicName, string topic, string message, CancellationToken cancellationToken)
    {
        Exception exception = null;

        try
        {
            await ProcessMessage(topicName, message, cancellationToken);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error when processing message from Redis with topic '{topic}': {message}", topic, e.Message);

            exception = e;
        }

        if (_saveToDb || exception != null)
            await SaveMessageToDb(topic, message, exception, cancellationToken);
    }

    private async Task ProcessMessage(string topicName, string message, CancellationToken cancellationToken)
    {
        var stopWatch = new Stopwatch();
        stopWatch.Start();

        _logger.LogDebug("Process message from Redis");

        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        try
        {
            switch (topicName)
            {
                default:
                    await Task.Delay(0);
                    break;
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error when processing message from Redis: {message}", e.Message);

            stopWatch.Stop();

            return;
        }

        _logger.LogInformation("Process message from Redis success with topic '{topicName}' ({elapsed}ms)", topicName, stopWatch.Elapsed.TotalMilliseconds);

        stopWatch.Stop();
    }

    private async Task SaveMessageToDb(
        string topic, string message, Exception exception, CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var record = new RecievedKafkaMessages
            {
                Id = Guid.NewGuid(),
                Message = message,
                Offset = 0,
                Partition = 0,
                Topic = topic,
                TimeIn = DateTime.UtcNow,
                Error = exception?.Message,
                InnerMessage = exception?.InnerException?.Message,
                StackTrace = exception?.StackTrace,
                Status = exception switch
                {
                    BrokenCircuitException or
                    BulkheadRejectedException or
                    RateLimitRejectedException => (int?)(byte)ProcessStatus.Process,
                    null => (int?)(byte)ProcessStatus.Succeed,
                    _ => (int?)(byte)ProcessStatus.Failed,
                }
            };

            record.TimeFinish = record.Status == (byte)ProcessStatus.Process ? null : DateTime.UtcNow;

            await mediator.Send(
                new CreateReceivedMessageCommand
                {
                    Message = record
                },
                cancellationToken);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error when save message from Redis to database: {message}", e.Message);
        }
    }
}