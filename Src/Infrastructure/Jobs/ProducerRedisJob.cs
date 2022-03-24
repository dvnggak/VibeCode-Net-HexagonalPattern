using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using MsCbm.Application.Dtos;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Quartz;

namespace MsCbm.Infrastructure.Jobs;

/// <summary>
/// ProducerRedisJob
/// </summary>
[DisallowConcurrentExecution]
public class ProducerRedisJob : IJob
{
    private readonly IProducerService _producerService;
    private readonly IRedisService _redisService;
    private readonly ILogger<ProducerRedisJob> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProducerRedisJob"/> class.
    /// </summary>
    /// <param name="producerService"></param>
    /// <param name="redisService"></param>
    /// <param name="logger"></param>
    public ProducerRedisJob(IProducerService producerService, IRedisService redisService, ILogger<ProducerRedisJob> logger)
    {
        _producerService = producerService;
        _redisService = redisService;
        _logger = logger;
    }

    /// <summary>
    /// Execute
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            _logger.LogDebug("Process produce message from Redis");

            for (var i = 0; i < Constants.DefaultTotalMaxProcess; i++)
            {
                var value = "";
                var isValid = false;

                try
                {
                    value = await _redisService.ListLeftPopAsync(Constants.RedisSubKeyProduceMessage);

                    if (value == null)
                        break;

                    var redisMessage = JsonConvert.DeserializeObject<MessageDto>(value, JsonExtensions.SerializerSettings());

                    isValid = true;

                    await _producerService.SendAsync(redisMessage.Name, redisMessage.Value);
                }
                catch (Exception e)
                {
                    _logger.LogError("Error when running worker produce message from Redis: {message}", e.Message);

                    if (!isValid && !string.IsNullOrEmpty(value))
                        await _redisService.ListRightPushAsync(Constants.RedisSubKeyProduceMessage, value);

                    throw;
                }
            }

            _logger.LogDebug("Produce message from Redis success");
        }
        catch (Exception e)
        {
            _logger.LogError("Error when running worker produce message from Redis: {message}", e.Message);
        }

        _logger.LogDebug("Produce message from Redis done");
    }
}