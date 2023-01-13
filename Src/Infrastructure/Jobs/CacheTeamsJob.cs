// ------------------------------------------------------------------------------------
// CacheTeamsJob.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MsCbm.Application.Common.Models;
using Quartz;

namespace MsCbm.Infrastructure.Jobs;

/// <summary>
/// CacheTeamsJob
/// </summary>
[DisallowConcurrentExecution]
public class CacheTeamsJob : IJob
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<CacheTeamsJob> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CacheTeamsJob"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory"></param>
    /// <param name="logger"></param>
    public CacheTeamsJob(IServiceScopeFactory serviceScopeFactory, ILogger<CacheTeamsJob> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    /// <summary>
    /// Execute
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public Task Execute(IJobExecutionContext context)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var ch = scope.ServiceProvider.GetRequiredService<IMemoryCache>();
        var appSet = scope.ServiceProvider.GetRequiredService<AppSetting>();

        var ctm = GetCounter(ch);
        var hours = (DateTime.UtcNow - ctm.Date).TotalHours;

        if (hours < appSet.Bot.CacheMsTeam.Hours)
            return Task.CompletedTask;

        _logger.LogWarning($"Resetting CacheMSTeams");

        ctm.Counter = 0;
        ctm.Date = DateTime.UtcNow;

        SetCounter(ctm, ch);

        return Task.CompletedTask;
    }

    private static void SetCounter(CacheMsTeam cacheMsTeam, IMemoryCache mc)
    {
        var cacheEntryOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromDays(2));
        mc.Set("CacheMSTeams", cacheMsTeam, cacheEntryOptions);
    }

    private static CacheMsTeam GetCounter(IMemoryCache mc)
    {
        var isExist = mc.TryGetValue("CacheMSTeams", out CacheMsTeam cacheMsTeam);

        if (isExist)
            return cacheMsTeam;

        cacheMsTeam = new CacheMsTeam { Counter = 0, Date = DateTime.UtcNow };

        return cacheMsTeam;
    }
}
