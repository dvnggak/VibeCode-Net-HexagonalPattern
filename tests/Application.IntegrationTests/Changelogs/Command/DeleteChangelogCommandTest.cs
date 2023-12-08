using NetCa.Application.Changelogs.Commands.DeleteChangelog;
using NetCa.Domain.Entities;
using NetCa.Infrastructure.Persistence;
using static NetCa.Application.IntegrationTests.Testing;

namespace NetCa.Application.IntegrationTests.Changelogs.Command;

/// <summary>
/// DeleteChangelogCommandTest
/// </summary>
public class DeleteChangelogCommandTest : BaseTestFixture
{
    /// <summary>
    /// ShouldDeleteChangelog
    /// </summary>
    /// <param name="changeDate"/>
    /// <param name="shouldDelete"/>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [TestCase("2000-01-01", true)]
    [TestCase("2100-01-01", false)]
    public async Task ShouldDeleteChangelog(DateTime changeDate, bool shouldDelete)
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var query = new DeleteChangelogCommand();

        var id = Guid.NewGuid();

        context.Changelogs.Add(new Changelog { Id = id, ChangeDate = changeDate });

        await context.SaveChangesAsync().ConfigureAwait(false);

        var test = await context
            .Changelogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id.Equals(id))
            .ConfigureAwait(false);

        test.Should().NotBeNull();

        (await SendAsync(query).ConfigureAwait(false)).Should().BeTrue();

        test = await context
            .Changelogs
            .FirstOrDefaultAsync(x => x.Id.Equals(id))
            .ConfigureAwait(false);

        if (shouldDelete)
        {
            test.Should().BeNull();
        }
        else
        {
            test.Should().NotBeNull();
        }
    }
}
