using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MsCbm.Application.Changelogs.Commands.DeleteChangelog;
using MsCbm.Application.KafkaLog.Delete;
using Quartz;

namespace MsCbm.Infrastructure.Jobs;

/// <summary>
/// DeleteChangelogJob
/// </summary>
[DisallowConcurrentExecution]
public class DeleteChangelogJob : IJob
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<DeleteChangelogJob> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteChangelogJob"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory"></param>
    /// <param name="logger"></param>
    public DeleteChangelogJob(IServiceScopeFactory serviceScopeFactory, ILogger<DeleteChangelogJob> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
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
            _logger.LogDebug("Process delete changelog");

            using var scope = _serviceScopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            await mediator.Send(new DeleteChangelogCommand());
            await mediator.Send(new DeleteReceivedMessageCommand());
            await mediator.Send(new DeleteSendMessageCommand());
        }
        catch (Exception e)
        {
            _logger.LogError("Error when running worker delete changelog: {message}", e.Message);
        }
        finally
        {
            _logger.LogDebug("Delete changelog done");
        }
    }
}