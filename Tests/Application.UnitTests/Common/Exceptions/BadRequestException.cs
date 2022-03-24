using FluentAssertions;
using MsCbm.Application.Common.Exceptions;
using NUnit.Framework;

namespace MsCbm.Application.UnitTests.Common.Exceptions
{
    public class BadRequestExceptionTests
    {
        [Test]
        [TestCase("Data Not Found")]
        public void DefaultConstructorCreatesAnExceptionWithMessage(string message)
        {
            var actual = new BadRequestException(message);

            actual.Message.Should().BeEquivalentTo(message);
        }
    }
}
