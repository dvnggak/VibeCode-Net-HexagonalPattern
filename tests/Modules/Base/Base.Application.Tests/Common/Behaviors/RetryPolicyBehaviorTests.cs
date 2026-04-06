// -----------------------------------------------------------------------------------
// Filename: RetryPolicyBehaviorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Behaviours;

namespace NetCa.Modules.Base.Application.Tests.Common.Behaviors;

[TestFixture]
public class RetryPolicyBehaviorTests
{
    private ILogger<RetryPolicyBehavior<TestCommand, TestResult>> _logger = null!;
    private IHostEnvironment _environment = null!;

    [SetUp]
    public void SetUp()
    {
        _logger = Substitute.For<ILogger<RetryPolicyBehavior<TestCommand, TestResult>>>();
        _environment = Substitute.For<IHostEnvironment>();
    }

    [Test]
    public async Task ExecuteAsync_WhenTestEnvironment_SkipsRetry()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Test");
        var behavior = new RetryPolicyBehavior<TestCommand, TestResult>(_logger, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenNoAttribute_SkipsRetry()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var behavior = new RetryPolicyBehavior<TestCommand, TestResult>(_logger, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenAttributeDisabled_SkipsRetry()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var logger = Substitute.For<ILogger<RetryPolicyBehavior<DisabledRetryCommand, TestResult>>>();
        var behavior = new RetryPolicyBehavior<DisabledRetryCommand, TestResult>(logger, _environment);
        var command = new DisabledRetryCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenAttributeEnabled_RetriesOnTransientException()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var logger = Substitute.For<ILogger<RetryPolicyBehavior<RetryCommand, TestResult>>>();
        var behavior = new RetryPolicyBehavior<RetryCommand, TestResult>(logger, _environment);
        var command = new RetryCommand();
        var callCount = 0;
        var expected = new TestResult { Value = "retry-ok" };

        CommandDelegate<TestResult> next = () =>
        {
            callCount++;
            if (callCount < 2)
            {
                throw new InvalidOperationException("transient");
            }

            return Task.FromResult(expected);
        };

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
        callCount.ShouldBe(2);
    }
}

[RetryPolicy(RetryCount = 3, SleepDuration = 10, Enabled = true)]
public record RetryCommand : ICommand<TestResult>;

[RetryPolicy(Enabled = false)]
public record DisabledRetryCommand : ICommand<TestResult>;
