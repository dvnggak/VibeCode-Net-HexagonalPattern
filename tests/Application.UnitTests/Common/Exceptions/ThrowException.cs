using FluentAssertions;
using MsCbm.Application.Common.Exceptions;
using NUnit.Framework;

namespace MsCbm.Application.UnitTests.Common.Exceptions
{
    public class ThrowExceptionTests
    {
        [Test]
        [TestCase("Data Not Found")]
        public void DefaultConstructorCreatesAnExceptionWithMessage(string message)
        {
            var actual = new ThrowException(message);

            actual.Message.Should().BeEquivalentTo(message);
        }
    }
}
