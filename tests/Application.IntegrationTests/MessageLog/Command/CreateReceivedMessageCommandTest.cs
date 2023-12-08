using NetCa.Application.MessageLog.Create;
using NetCa.Domain.Entities;
using NetCa.Infrastructure.Persistence;
using static NetCa.Application.IntegrationTests.Testing;

namespace NetCa.Application.IntegrationTests.MessageLog.Command;

/// <summary>
/// CreateReceivedMessageCommandTest
/// </summary>
public class CreateReceivedMessageCommandTest : BaseTestFixture
{
    /// <summary>
    /// ShouldCreateReceivedMessage
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldCreateReceivedMessage()
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var id = Guid.NewGuid();

        var query = new CreateReceivedMessageCommand
        {
            Message = new ReceivedMessageBroker { Id = id }
        };

        await SendAsync(query).ConfigureAwait(false);

        var test = await context.ReceivedMessageBroker
            .FirstOrDefaultAsync(x => x.Id.Equals(id)).ConfigureAwait(false);

        test.Should().NotBeNull();
    }
}
