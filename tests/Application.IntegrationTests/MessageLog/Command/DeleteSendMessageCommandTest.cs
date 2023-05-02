using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MsCbm.Application.KafkaLog.Delete;
using MsCbm.Domain.Entities;
using MsCbm.Infrastructure.Persistence;
using NUnit.Framework;
using static MsCbm.Application.IntegrationTests.Testing;

namespace MsCbm.Application.IntegrationTests.MessageLog.Command;

/// <summary>
/// DeleteSendMessageCommandTest
/// </summary>
public class DeleteSendMessageCommandTest
{
    [Test]
    [TestCase("2000-01-01", true)]
    [TestCase("2100-01-01", false)]
    public async Task ShouldDeleteSendMessage(DateTime changeDate, bool shouldDelete)
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var query = new DeleteSendMessageCommand();

        var id = Guid.NewGuid();

        context.KafkaMessage.Add(new KafkaMessage
        {
            Id = id,
            StoredDate = changeDate
        });

        await context.SaveChangesAsync();

        var test = await context.KafkaMessage
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id.Equals(id));

        test.Should().NotBeNull();

        (await SendAsync(query)).Should().BeTrue();

        test = await context.KafkaMessage
            .FirstOrDefaultAsync(x => x.Id.Equals(id));

        if (shouldDelete)
            test.Should().BeNull();
        else
            test.Should().NotBeNull();
    }
}