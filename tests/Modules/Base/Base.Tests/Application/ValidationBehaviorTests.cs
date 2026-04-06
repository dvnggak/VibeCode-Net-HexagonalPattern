// -----------------------------------------------------------------------------------
// Filename: ValidationBehaviorTests.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Tests.Application;

/// <summary>
/// ValidationBehaviorTests
/// </summary>
public class ValidationBehaviorTests
{
    private sealed class TestCommand : ICommand<string>
    {
        public string? Name { get; set; }
    }

    private sealed class TestCommandValidator : AbstractValidator<TestCommand>
    {
        public TestCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }

    /// <summary>
    /// ExecuteAsync_NoValidators_Should_Call_Next
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task ExecuteAsync_NoValidators_Should_Call_Next()
    {
        var behavior = new ValidationBehavior<TestCommand, string>(Array.Empty<IValidator<TestCommand>>());
        var cmd = new TestCommand { Name = "ok" };

        CommandDelegate<string> next = () => Task.FromResult("OK");

        var result = await behavior.ExecuteAsync(cmd, next, CancellationToken.None).ConfigureAwait(false);
        result.ShouldBe("OK");
    }

    /// <summary>
    /// ExecuteAsync_Invalid_Command_Should_Throw_ValidationException
    /// </summary>
    [Test]
    public void ExecuteAsync_Invalid_Command_Should_Throw_ValidationException()
    {
        var validators = new[] { new TestCommandValidator() };
        var behavior = new ValidationBehavior<TestCommand, string>(validators);
        var cmd = new TestCommand { Name = "" };

        CommandDelegate<string> next = () => Task.FromResult("OK");

        Assert.ThrowsAsync<NetCa.Modules.Base.Application.Common.Exceptions.ValidationException>(
            async () => await behavior.ExecuteAsync(cmd, next, CancellationToken.None).ConfigureAwait(false));
    }

    /// <summary>
    /// ExecuteAsync_Valid_Command_Should_Call_Next
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task ExecuteAsync_Valid_Command_Should_Call_Next()
    {
        var validators = new[] { new TestCommandValidator() };
        var behavior = new ValidationBehavior<TestCommand, string>(validators);
        var cmd = new TestCommand { Name = "valid" };

        CommandDelegate<string> next = () => Task.FromResult("OK");

        var result = await behavior.ExecuteAsync(cmd, next, CancellationToken.None).ConfigureAwait(false);
        result.ShouldBe("OK");
    }
}
