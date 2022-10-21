// ------------------------------------------------------------------------------------
// IApplicationDbContext.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using MsCbm.Domain.Entities;

namespace MsCbm.Application.Common.Interfaces;

/// <summary>
/// IApplicationDbContext
/// </summary>
public interface IApplicationDbContext
{
#pragma warning disable
    public DbSet<Changelog> Changelogs { get; set; }
    public DbSet<KafkaMessage> KafkaMessage { get; set; }
    public DbSet<RecievedKafkaMessages> RecievedKafkaMessages { get; set; }
#pragma warning restore

    /// <summary>
    /// Gets database
    /// </summary>
    public DatabaseFacade Database { get; }

    /// <summary>
    /// AsNoTracking
    /// </summary>
    public void AsNoTracking();

    /// <summary>
    /// Clear
    /// </summary>
    public void Clear();

    /// <summary>
    /// Execute using EF Core resiliency strategy
    /// </summary>
    /// <param name="action"></param>
    /// <returns></returns>
    public Task ExecuteResiliencyAsync(Func<Task> action);

    /// <summary>
    /// SaveChangesAsync
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}