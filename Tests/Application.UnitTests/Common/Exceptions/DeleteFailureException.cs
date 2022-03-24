using FluentAssertions;
using MsCbm.Application.Common.Exceptions;
using NUnit.Framework;

namespace MsCbm.Application.UnitTests.Common.Exceptions
{
    public class DeleteFailureExceptionTests
    {
        [Test]
        [TestCase("Changelog", "Id", "Data Not Found")]
        public void DefaultConstructorCreatesAnExceptionWithMessage(string name, string key, string message)
        {
            var actual = new DeleteFailureException(name, key, message);

            actual.Message.Should().BeEquivalentTo($"Deletion of entity \"{name}\" ({key}) failed. {message}");
        }
    }
}
