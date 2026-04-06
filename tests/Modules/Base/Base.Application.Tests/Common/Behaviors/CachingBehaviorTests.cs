// -----------------------------------------------------------------------------------
// Filename: CachingBehaviorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Text.Json;
using NetCa.Modules.Base.Application.Common.Behaviours;
using NetCa.Modules.Base.Application.Common.Identity;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models;

namespace NetCa.Modules.Base.Application.Tests.Common.Behaviors;

[TestFixture]
public class CachingBehaviorTests
{
    private IDistributedCache _cache = null!;
    private ICurrentUser _currentUser = null!;
    private ILogger<CachingBehavior<TestCommand, TestResult>> _logger = null!;
    private IHostEnvironment _environment = null!;
    private AppSetting _appSetting = null!;

    [SetUp]
    public void SetUp()
    {
        _cache = Substitute.For<IDistributedCache>();
        _currentUser = Substitute.For<ICurrentUser>();
        _logger = Substitute.For<ILogger<CachingBehavior<TestCommand, TestResult>>>();
        _environment = Substitute.For<IHostEnvironment>();
        _currentUser.UserId.Returns("user-123");
        _appSetting = new AppSetting
        {
            RedisServer = new RedisServer
            {
                IsEnabled = true,
                DefaultCacheDurationInMinutes = 30,
            },
        };
    }

    [Test]
    public async Task ExecuteAsync_WhenTestEnvironment_SkipsCaching()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Test");
        var behavior = new CachingBehavior<TestCommand, TestResult>(_cache, _currentUser, _logger, [], _environment, _appSetting);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
        await _cache.DidNotReceive().GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task ExecuteAsync_WhenNoCachePolicy_PassesThrough()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var behavior = new CachingBehavior<TestCommand, TestResult>(_cache, _currentUser, _logger, [], _environment, _appSetting);
        var command = new TestCommand();
        var expected = new TestResult { Value = "ok" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.ShouldBe(expected);
        await _cache.DidNotReceive().GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task ExecuteAsync_WhenCacheHit_ReturnsCachedResult()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var cachePolicy = Substitute.For<ICachePolicy<TestCommand, TestResult>>();
        cachePolicy.GetCacheKey(Arg.Any<TestCommand>(), Arg.Any<string?>()).Returns("test-cache-key");
        cachePolicy.SlidingExpiration.Returns((TimeSpan?)null);
        cachePolicy.AbsoluteExpiration.Returns((DateTimeOffset?)null);
        cachePolicy.AbsoluteExpirationRelativeToNow.Returns(TimeSpan.FromMinutes(5));

        var cachedResult = new TestResult { Value = "cached" };
        var cachedBytes = JsonSerializer.SerializeToUtf8Bytes(cachedResult);
        _cache.GetAsync("test-cache-key", Arg.Any<CancellationToken>()).Returns(Task.FromResult<byte[]?>(cachedBytes));

        var behavior = new CachingBehavior<TestCommand, TestResult>(_cache, _currentUser, _logger, [cachePolicy], _environment, _appSetting);
        var command = new TestCommand();
        var callCount = 0;
        CommandDelegate<TestResult> next = () =>
        {
            callCount++;
            return Task.FromResult(new TestResult { Value = "fresh" });
        };

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.Value.ShouldBe("cached");
        callCount.ShouldBe(0); // next should NOT be called
    }

    [Test]
    public async Task ExecuteAsync_WhenCacheMiss_ExecutesAndCachesResult()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var cachePolicy = Substitute.For<ICachePolicy<TestCommand, TestResult>>();
        cachePolicy.GetCacheKey(Arg.Any<TestCommand>(), Arg.Any<string?>()).Returns("test-cache-key");
        cachePolicy.SlidingExpiration.Returns((TimeSpan?)null);
        cachePolicy.AbsoluteExpiration.Returns((DateTimeOffset?)null);
        cachePolicy.AbsoluteExpirationRelativeToNow.Returns(TimeSpan.FromMinutes(5));

        _cache.GetAsync("test-cache-key", Arg.Any<CancellationToken>()).Returns(Task.FromResult<byte[]?>(null));

        var behavior = new CachingBehavior<TestCommand, TestResult>(_cache, _currentUser, _logger, [cachePolicy], _environment, _appSetting);
        var command = new TestCommand();
        var expected = new TestResult { Value = "fresh" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.Value.ShouldBe("fresh");
        await _cache.Received(1).SetAsync(
            "test-cache-key",
            Arg.Any<byte[]>(),
            Arg.Any<DistributedCacheEntryOptions>(),
            Arg.Any<CancellationToken>()
        );
    }

    [Test]
    public async Task ExecuteAsync_WhenNoPolicyExpiration_UsesDefaultDuration()
    {
        // Arrange
        _environment.EnvironmentName.Returns("Development");
        var cachePolicy = Substitute.For<ICachePolicy<TestCommand, TestResult>>();
        cachePolicy.GetCacheKey(Arg.Any<TestCommand>(), Arg.Any<string?>()).Returns("test-cache-key");
        cachePolicy.SlidingExpiration.Returns((TimeSpan?)null);
        cachePolicy.AbsoluteExpiration.Returns((DateTimeOffset?)null);
        cachePolicy.AbsoluteExpirationRelativeToNow.Returns((TimeSpan?)null);

        _cache.GetAsync("test-cache-key", Arg.Any<CancellationToken>()).Returns(Task.FromResult<byte[]?>(null));

        var behavior = new CachingBehavior<TestCommand, TestResult>(_cache, _currentUser, _logger, [cachePolicy], _environment, _appSetting);
        var command = new TestCommand();
        var expected = new TestResult { Value = "fresh" };
        CommandDelegate<TestResult> next = () => Task.FromResult(expected);

        // Act
        var result = await behavior.ExecuteAsync(command, next, CancellationToken.None);

        // Assert
        result.Value.ShouldBe("fresh");
        await _cache.Received(1).SetAsync(
            "test-cache-key",
            Arg.Any<byte[]>(),
            Arg.Is<DistributedCacheEntryOptions>(o =>
                o.AbsoluteExpirationRelativeToNow == TimeSpan.FromMinutes(30)),
            Arg.Any<CancellationToken>()
        );
    }
}
