// -----------------------------------------------------------------------------------
// Filename: RateLimitPolicyBehaviorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Behaviours;

namespace NetCa.Modules.Base.Application.Tests.Common.Behaviors;

[TestFixture]
public class RateLimitPolicyBehaviorTests
{
    private IHostEnvironment _environment = null!;
    private AppSetting _appSetting = null!;

    [SetUp]
    public void SetUp()
    {
        _environment = Substitute.For<IHostEnvironment>();
        _appSetting = new AppSetting
        {
            ResiliencyPolicy = new ResiliencyPolicy
            {
                RateLimit = new RateLimitPolicy { Enabled = true, NumberOfAllowedExecutions = 100, DurationLimit = 1, Burst = 1 }
            }
        };
    }

    [Test]
    public async Task ExecuteAsync_WhenTestEnvironment_SkipsRateLimit()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Test");
        var behavior = new RateLimitPolicyBehavior<TestCommand, TestResult>(_appSetting, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenNonProductionEnvironment_SkipsRateLimit()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var behavior = new RateLimitPolicyBehavior<TestCommand, TestResult>(_appSetting, _environment);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }

    [Test]
    public async Task ExecuteAsync_WhenAttributeDisabled_SkipsRateLimit()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Production");
        var behavior = new RateLimitPolicyBehavior<DisabledRateLimitCommand, TestResult>(_appSetting, _environment);
        var command = new DisabledRateLimitCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
    }
}

[RateLimitPolicy(Enabled = false)]
public record DisabledRateLimitCommand : ICommand<TestResult>;
