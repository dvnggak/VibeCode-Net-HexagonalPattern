using NetCa.Application.MessageLog.Create;
using NetCa.Domain.Entities;
using NetCa.Infrastructure.Persistence;
using static NetCa.Application.IntegrationTests.Testing;

namespace NetCa.Application.IntegrationTests.MessageLog.Command;

/// <summary>
/// CreateSendMessageCommandTest
/// </summary>
public class CreateSendMessageCommandTest : BaseTestFixture
{
    /// <summary>
    /// ShouldCreateSendMessage
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldCreateSendMessage()
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var id = Guid.NewGuid();

        var query = new CreateSendMessageCommand
        {
            MessageBroker = new MessageBroker { Id = id }
        };

        await SendAsync(query).ConfigureAwait(false);

        var test = await context.MessageBroker
            .FirstOrDefaultAsync(x => x.Id.Equals(id)).ConfigureAwait(false);

        test.Should().NotBeNull();
    }
}
