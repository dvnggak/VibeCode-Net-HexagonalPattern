using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using Quartz;

namespace MsCbm.Infrastructure.Jobs;

/// <summary>
/// ProducerDbJob
/// </summary>
[DisallowConcurrentExecution]
public class ProducerDbJob : IJob
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly IProducerService _producerService;
    private readonly ILogger<ProducerDbJob> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProducerDbJob"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory"></param>
    /// <param name="producerService"></param>
    /// <param name="logger"></param>
    public ProducerDbJob(
        IServiceScopeFactory serviceScopeFactory,
        IProducerService producerService,
        ILogger<ProducerDbJob> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _producerService = producerService;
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
            _logger.LogDebug("Process produce message from database");

            using var scope = _serviceScopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

            var entity = await db.KafkaMessage
                .Where(x => !x.IsSend)
                .OrderBy(x => x.StoredDate)
                .Take(Constants.DefaultTotalMaxProcess)
                .AsNoTracking()
                .ToListAsync(context.CancellationToken);

            foreach (var item in entity)
                await _producerService.SendAsync(item.Topic, item.Message);

            db.KafkaMessage.RemoveRange(entity);

            await db.SaveChangesAsync(context.CancellationToken);

            _logger.LogDebug("Produce message from database success");
        }
        catch (Exception e)
        {
            _logger.LogError("Error when running worker produce message from database: {message}", e.Message);
        }

        _logger.LogDebug("Produce message from database done");
    }
}