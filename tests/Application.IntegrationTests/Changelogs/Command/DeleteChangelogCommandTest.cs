using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MsCbm.Application.Changelogs.Commands.DeleteChangelog;
using MsCbm.Domain.Entities;
using MsCbm.Infrastructure.Persistence;
using NUnit.Framework;
using static MsCbm.Application.IntegrationTests.Testing;

namespace MsCbm.Application.IntegrationTests.Changelogs.Command;

/// <summary>
/// DeleteChangelogCommandTest
/// </summary>
public class DeleteChangelogCommandTest
{
    [Test]
    [TestCase("2000-01-01", true)]
    [TestCase("2100-01-01", false)]
    public async Task ShouldDeleteChangelog(DateTime changeDate, bool shouldDelete)
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var query = new DeleteChangelogCommand();

        var id = Guid.NewGuid();

        context.Changelogs.Add(new Changelog
        {
            Id = id,
            ChangeDate = changeDate
        });

        await context.SaveChangesAsync();

        var test = await context.Changelogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id.Equals(id));

        test.Should().NotBeNull();

        (await SendAsync(query)).Should().BeTrue();

        test = await context.Changelogs
            .FirstOrDefaultAsync(x => x.Id.Equals(id));

        if (shouldDelete)
            test.Should().BeNull();
        else
            test.Should().NotBeNull();
    }
}