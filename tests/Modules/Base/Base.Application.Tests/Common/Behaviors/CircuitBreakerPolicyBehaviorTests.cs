// -----------------------------------------------------------------------------------
// Filename: CircuitBreakerPolicyBehaviorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Behaviours;

namespace NetCa.Modules.Base.Application.Tests.Common.Behaviors;

[TestFixture]
public class CircuitBreakerPolicyBehaviorTests
{
    private ILogger<CircuitBreakerPolicyBehavior<TestCommand, TestResult>> _logger = null!;
    private IHostEnvironment _environment = null!;
    private AppSetting _appSetting = null!;

    [SetUp]
    public void SetUp()
    {
        _logger = Substitute.For<ILogger<CircuitBreakerPolicyBehavior<TestCommand, TestResult>>>();
        _environment = Substitute.For<IHostEnvironment>();
        _appSetting = new AppSetting
        {
            ResiliencyPolicy = new ResiliencyPolicy
            {
                CircuitBreaker = new CircuitBreakerPolicy { Enabled = true, ExceptionAllowed = 5, DurationOfBreak = 10 }
            }
        };
    }

    [Test]
    public async Task ExecuteAsync_WhenTestEnvironment_SkipsCircuitBreaker()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Test");
        var behavior = new CircuitBreakerPolicyBehavior<TestCommand, TestResult>(_logger, _appSetting, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenGlobalDisabled_SkipsCircuitBreaker()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        _appSetting.ResiliencyPolicy.CircuitBreaker.Enabled = false;
        var behavior = new CircuitBreakerPolicyBehavior<TestCommand, TestResult>(_logger, _appSetting, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenEnabled_ExecutesThroughCircuitBreaker()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var behavior = new CircuitBreakerPolicyBehavior<TestCommand, TestResult>(_logger, _appSetting, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "cb-ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }
}
