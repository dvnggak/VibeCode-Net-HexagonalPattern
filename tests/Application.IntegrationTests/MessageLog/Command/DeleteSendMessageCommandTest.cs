using NetCa.Application.MessageLog.Delete;
using NetCa.Domain.Entities;
using NetCa.Infrastructure.Persistence;
using static NetCa.Application.IntegrationTests.Testing;

namespace NetCa.Application.IntegrationTests.MessageLog.Command;

/// <summary>
/// DeleteSendMessageCommandTest
/// </summary>
public class DeleteSendMessageCommandTest : BaseTestFixture
{
    /// <summary>
    /// ShouldDeleteSendMessage
    /// </summary>
    /// <param name="changeDate"/>
    /// <param name="shouldDelete"/>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [TestCase("2000-01-01", true)]
    [TestCase("2100-01-01", false)]
    public async Task ShouldDeleteSendMessage(DateTime changeDate, bool shouldDelete)
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var query = new DeleteSendMessageCommand();

        var id = Guid.NewGuid();

        context.MessageBroker.Add(new MessageBroker
        {
            Id = id,
            StoredDate = changeDate
        });

        await context.SaveChangesAsync().ConfigureAwait(false);

        var test = await context.MessageBroker
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id.Equals(id)).ConfigureAwait(false);

        test.Should().NotBeNull();

        (await SendAsync(query).ConfigureAwait(false)).Should().BeTrue();

        test = await context.MessageBroker
            .FirstOrDefaultAsync(x => x.Id.Equals(id)).ConfigureAwait(false);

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
