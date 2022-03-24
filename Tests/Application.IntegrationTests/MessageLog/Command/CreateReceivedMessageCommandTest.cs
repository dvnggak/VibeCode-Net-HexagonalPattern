using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MsCbm.Application.MessageLog.Create;
using MsCbm.Domain.Entities;
using MsCbm.Infrastructure.Persistence;
using NUnit.Framework;
using static MsCbm.Application.IntegrationTests.Testing;

namespace MsCbm.Application.IntegrationTests.MessageLog.Command;

/// <summary>
/// CreateReceivedMessageCommandTest
/// </summary>
public class CreateReceivedMessageCommandTest
{
    [Test]
    public async Task ShouldCreateReceivedMessage()
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var id = Guid.NewGuid();

        var query = new CreateReceivedMessageCommand
        {
            Message = new RecievedKafkaMessages { Id = id }
        };

        (await SendAsync(query)).Should();

        var test = await context.RecievedKafkaMessages
            .FirstOrDefaultAsync(x => x.Id.Equals(id));

        test.Should().NotBeNull();
    }
}