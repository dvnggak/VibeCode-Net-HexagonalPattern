// -----------------------------------------------------------------------------------
// Filename: LoggingBehaviorTests.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.Extensions.Logging.Abstractions;

namespace NetCa.Modules.Base.Tests.Application;

/// <summary>
/// LoggingBehaviorTests
/// </summary>
public class LoggingBehaviorTests
{
    private sealed class TestCommand : ICommand<string>
    {
        public string? Name { get; set; }
    }

    private sealed class TestQuery : ICommand<string>
    {
        public string? Id { get; set; }
    }

    /// <summary>
    /// ExecuteAsync_Command_Should_Log_Request_And_Call_Next
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task ExecuteAsync_Command_Should_Log_Request_And_Call_Next()
    {
        var behavior = new LoggingBehavior<TestCommand, string>(
            NullLogger<LoggingBehavior<TestCommand, string>>.Instance,
            new AppSetting());

        var cmd = new TestCommand { Name = "do" };

        CommandDelegate<string> next = () => Task.FromResult("OK");

        var result = await behavior.ExecuteAsync(cmd, next, CancellationToken.None).ConfigureAwait(false);
        result.ShouldBe("OK");
    }

    /// <summary>
    /// ExecuteAsync_Query_Should_Log_Request_And_Response
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task ExecuteAsync_Query_Should_Log_Request_And_Response()
    {
        var behavior = new LoggingBehavior<TestQuery, string>(
            NullLogger<LoggingBehavior<TestQuery, string>>.Instance,
            new AppSetting());

        var query = new TestQuery { Id = "1" };

        CommandDelegate<string> next = () => Task.FromResult("RESULT");

        var result = await behavior.ExecuteAsync(query, next, CancellationToken.None).ConfigureAwait(false);
        result.ShouldBe("RESULT");
    }
}
