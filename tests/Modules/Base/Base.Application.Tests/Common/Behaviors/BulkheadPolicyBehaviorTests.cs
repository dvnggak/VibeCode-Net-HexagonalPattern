// -----------------------------------------------------------------------------------
// Filename: BulkheadPolicyBehaviorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Behaviours;

namespace NetCa.Modules.Base.Application.Tests.Common.Behaviors;

[TestFixture]
public class BulkheadPolicyBehaviorTests
{
    private ILogger<BulkheadPolicyBehavior<TestCommand, TestResult>> _logger = null!;
    private IHostEnvironment _environment = null!;
    private AppSetting _appSetting = null!;

    [SetUp]
    public void SetUp()
    {
        _logger = Substitute.For<ILogger<BulkheadPolicyBehavior<TestCommand, TestResult>>>();
        _environment = Substitute.For<IHostEnvironment>();
        _appSetting = new AppSetting
        {
            ResiliencyPolicy = new ResiliencyPolicy
            {
                Bulkhead = new BulkheadPolicy { Enabled = true, MaxParallelization = 10, MaxQueuingActions = 5 }
            }
        };
    }

    [Test]
    public async Task ExecuteAsync_WhenTestEnvironment_SkipsBulkhead()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Test");
        var behavior = new BulkheadPolicyBehavior<TestCommand, TestResult>(_logger, _appSetting, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenAttributeDisabled_SkipsBulkhead()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var logger = Substitute.For<ILogger<BulkheadPolicyBehavior<DisabledBulkheadCommand, TestResult>>>();
        var behavior = new BulkheadPolicyBehavior<DisabledBulkheadCommand, TestResult>(logger, _appSetting, _environment);
        var command = new DisabledBulkheadCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenEnabled_ExecutesThroughBulkhead()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var behavior = new BulkheadPolicyBehavior<TestCommand, TestResult>(_logger, _appSetting, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "bulkhead-ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }
}

// Test types
public record TestCommand : ICommand<TestResult>;

[BulkheadPolicy(Enabled = false)]
public record DisabledBulkheadCommand : ICommand<TestResult>;

public record TestResult
{
    public string Value { get; set; } = string.Empty;
}
