using FluentAssertions;

namespace FxKit.Tests.UnitTests.Validation;

public class ErrorListTests
{
    [Test]
    public void ReadingASingleError()
    {
        var errors = BakeValid<int>.Invalid("bad").UnwrapInvalid();

        errors.Count.Should().Be(1);
        errors[0].Should().Be("bad");
        errors.Invoking(e => e[1]).Should().Throw<ArgumentOutOfRangeException>();
        Enumerate(errors).Should().Equal("bad");
        errors.Should().Equal("bad");
    }

    [Test]
    public void ReadingSeveralErrors()
    {
        var errors = BakeValid<int>.Invalid(["bad", "worse"]).UnwrapInvalid();

        errors.Count.Should().Be(2);
        errors[1].Should().Be("worse");
        errors.Invoking(e => e[2]).Should().Throw<ArgumentOutOfRangeException>();
        Enumerate(errors).Should().Equal("bad", "worse");
        errors.Should().Equal("bad", "worse");
    }

    [Test]
    public void ReadingASingleErrorThatIsAnArray()
    {
        // We tell 1 error from several by the count, so an error that's an array itself
        // doesn't get mistaken for a list of errors.
        int[] error = [1, 2, 3];
        var errors = BakeValid<string>.Invalid(error).UnwrapInvalid();

        errors.Count.Should().Be(1);
        errors[0].Should().BeSameAs(error);
    }

    [Test]
    public void Equality()
    {
        var bad = BakeValid<int>.Invalid(["bad", "worse"]).UnwrapInvalid();
        var sameErrors = BakeValid<int>.Invalid(["bad", "worse"]).UnwrapInvalid();
        var otherOrder = BakeValid<int>.Invalid(["worse", "bad"]).UnwrapInvalid();

        bad.Equals(sameErrors).Should().BeTrue();
        bad.GetHashCode().Should().Be(sameErrors.GetHashCode());
        bad.Equals(otherOrder).Should().BeFalse();
        BakeValid<int>.Invalid("bad").UnwrapInvalid().Equals(bad).Should().BeFalse();
    }

    [Test]
    public void ConstructingInvalidWithNoErrors()
    {
        // An empty list of errors means valid, so an invalid one must have at least 1 error.
        var construct = () => Validation<int, string>.Invalid(Enumerable.Empty<string>());

        construct.Should().Throw<InvalidOperationException>();
    }

    private static List<string> Enumerate(ErrorList<string> errors)
    {
        // `foreach` over the struct uses its own enumerator.
        var result = new List<string>();
        foreach (var error in errors)
        {
            result.Add(error);
        }

        return result;
    }
}
