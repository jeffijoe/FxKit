using FluentAssertions;
using FxKit.Testing.FluentAssertions;

namespace FxKit.Tests.UnitTests.Validation;

public class ValidationNeverTests
{
    [Test]
    public void ImplicitConversion_WidensTheErrorType()
    {
        Validation<int, string> valid = Validation<int, Never>.Valid(5);

        valid.Should().BeValid(5);
    }

    [Test]
    public void IntoValid_ReturnsTheValue()
    {
        Validation<int, Never>.Valid(5).IntoValid().Should().Be(5);
    }
}
