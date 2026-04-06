// -----------------------------------------------------------------------------------
// Filename: FallbackBehaviorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Behaviours;
using NetCa.Modules.Base.Application.Common.Interfaces;

namespace NetCa.Modules.Base.Application.Tests.Common.Behaviors;

[TestFixture]
public class FallbackBehaviorTests
{
    private ILogger<FallbackBehavior<TestCommand, TestResult>> _logger = null!;
    private IHostEnvironment _environment = null!;

    [SetUp]
    public void SetUp()
    {
        _logger = Substitute.For<ILogger<FallbackBehavior<TestCommand, TestResult>>>();
        _environment = Substitute.For<IHostEnvironment>();
    }

    [Test]
    public async Task ExecuteAsync_WhenTestEnvironment_SkipsFallback()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Test");
        var behavior = new FallbackBehavior<TestCommand, TestResult>([], _logger, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenNoFallbackHandler_PassesThrough()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var behavior = new FallbackBehavior<TestCommand, TestResult>([], _logger, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenFallbackHandlerRegistered_CallsFallbackOnException()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var fallbackResult = new TestResult { Value = "fallback" };
        var fallbackHandler = Substitute.For<IFallbackHandler<TestCommand, TestResult>>();
        fallbackHandler
            .HandleFallback(Arg.Any<TestCommand>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(fallbackResult));

        var behavior = new FallbackBehavior<TestCommand, TestResult>([fallbackHandler], _logger, _environment);
        var command = new TestCommand();

        CommandDelegate<TestResult> next = () => throw new InvalidOperationException("primary failed");

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(fallbackResult);
        await fallbackHandler.Received(1).HandleFallback(command, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task ExecuteAsync_WhenFallbackHandlerRegistered_ReturnsNormalResultWhenNoException()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var fallbackHandler = Substitute.For<IFallbackHandler<TestCommand, TestResult>>();
        var behavior = new FallbackBehavior<TestCommand, TestResult>([fallbackHandler], _logger, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "normal" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
        await fallbackHandler.DidNotReceive().HandleFallback(Arg.Any<TestCommand>(), Arg.Any<CancellationToken>());
    }
}
