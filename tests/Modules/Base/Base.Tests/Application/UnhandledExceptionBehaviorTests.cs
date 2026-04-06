// -----------------------------------------------------------------------------------
// Filename: UnhandledExceptionBehaviorTests.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.Extensions.Logging.Abstractions;

namespace NetCa.Modules.Base.Tests.Application;

/// <summary>
/// UnhandledExceptionBehaviorTests
/// </summary>
public class UnhandledExceptionBehaviorTests
{
    private sealed class TestCommand : ICommand<string>
    {
        public string? Name { get; set; }
    }

    /// <summary>
    /// ExecuteAsync_Should_Rethrow_Business_Exceptions
    /// </summary>
    [Test]
    public void ExecuteAsync_Should_Rethrow_Business_Exceptions()
    {
        var behavior = new UnhandledExceptionBehavior<TestCommand, string>(
            NullLogger<TestCommand>.Instance,
            new AppSetting());

        var cmd = new TestCommand { Name = "x" };

        // NotFoundException (Ardalis)
        CommandDelegate<string> notFound = () => Task.FromException<string>(new Ardalis.GuardClauses.NotFoundException("id", "key"));
        Assert.ThrowsAsync<Ardalis.GuardClauses.NotFoundException>(
            async () => await behavior.ExecuteAsync(cmd, notFound, CancellationToken.None).ConfigureAwait(false));

        // ValidationException
        CommandDelegate<string> validation = () => Task.FromException<string>(new NetCa.Modules.Base.Application.Common.Exceptions.ValidationException());
        Assert.ThrowsAsync<NetCa.Modules.Base.Application.Common.Exceptions.ValidationException>(
            async () => await behavior.ExecuteAsync(cmd, validation, CancellationToken.None).ConfigureAwait(false));
    }

    /// <summary>
    /// ExecuteAsync_Should_Rethrow_Business_Exceptions
    /// </summary>
    [Test]
    public void ExecuteAsync_Should_Rethrow_OperationCanceledException()
    {
        var behavior = new UnhandledExceptionBehavior<TestCommand, string>(
            NullLogger<TestCommand>.Instance,
            new AppSetting());

        var cmd = new TestCommand { Name = "x" };
        CommandDelegate<string> canceled = () => Task.FromException<string>(new OperationCanceledException("canceled"));

        Assert.ThrowsAsync<OperationCanceledException>(
            async () => await behavior.ExecuteAsync(cmd, canceled, CancellationToken.None).ConfigureAwait(false));
    }

    /// <summary>
    /// ExecuteAsync_Should_Rethrow_Unhandled_Exception
    /// </summary>
    [Test]
    public void ExecuteAsync_Should_Rethrow_Unhandled_Exception()
    {
        var behavior = new UnhandledExceptionBehavior<TestCommand, string>(
            NullLogger<TestCommand>.Instance,
            new AppSetting());

        var cmd = new TestCommand { Name = "x" };
        CommandDelegate<string> unhandled = () => Task.FromException<string>(new InvalidOperationException("boom"));

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await behavior.ExecuteAsync(cmd, unhandled, CancellationToken.None).ConfigureAwait(false));
    }
}
