using FluentAssertions;
using FxKit.CompilerServices;
using FxKit.Testing.FluentAssertions;

namespace FxKit.Tests.UnitTests.Validation;

public partial class ValidationTests
{
    [Test]
    public void Match()
    {
        Validation<int, string> validation = Valid(1);
        validation.Match(
                Valid: v => v + 1,
                Invalid: _ => 0)
            .Should()
            .Be(2);

        validation = Invalid("nope");
        validation.Match(
                Valid: v => v + 1,
                Invalid: _ => 0)
            .Should()
            .Be(0);
    }

    [Test]
    public void Map()
    {
        Validation<int, string> validation = Valid(1);
        validation.Map(v => v + 1).Should().BeValid(2);

        validation = Invalid(["nope", "not good"]);
        validation.Map(v => v + 1).Should().BeInvalid(["nope", "not good"]);
    }

    [Test]
    public void FlatMap()
    {
        Validation<int, string> validation = Valid(1);

        validation.FlatMap(v => BakeErr<string>.Valid(v + 1)).Should().BeValid(2);
        validation.FlatMap(_ => BakeValid<int>.Invalid("nope")).Should().BeInvalid("nope");

        validation = Invalid(["nope", "not good"]);
        validation.FlatMap(v => BakeErr<string>.Valid(v + 1)).Should().BeInvalid(["nope", "not good"]);
        validation.FlatMap(_ =>
            {
                Assert.Fail("Unreachable");
                return BakeErr<string>.Valid(1);
            })
            .Should()
            .BeInvalid(["nope", "not good"]);
    }

    [Test]
    public void TraverseEnumerable()
    {
        int[] list = [1, 2, 3];

        list.Traverse(i => BakeErr<string>.Valid(i * 2)).Should().BeValid().Should().Equal(2, 4, 6);

        list.Traverse(i => BakeValid<int>.Invalid(i * 2)).Should().BeInvalid().Should().Equal(2, 4, 6);
    }

    [Test]
    public void SequenceEnumerable()
    {
        Validation<int, string>[] list = [1, 2, 3];

        list.Sequence().Should().BeValid().Should().Equal(1, 2, 3);

        list = ["bad", "worse"];
        list.Sequence().Should().BeInvalid(["bad", "worse"]);
    }

    [Test]
    public void ToOption()
    {
        Validation<int, string> validation = 1;
        validation.ToOption().Should().BeSome(1);

        validation = "invalid";
        validation.ToOption().Should().BeNone();
    }

    [Test]
    public void ToResult()
    {
        Validation<int, string> validation = 1;
        validation.ToResult().Should().BeOk(1);

        validation = Invalid(["bad", "worse"]);
        validation.ToResult().Should().BeErr().Errors.Should().Equal("bad", "worse");
    }

    [Test]
    public void Applying()
    {
        var arg1 = BakeErr<string>.Valid(1);
        var arg2 = BakeErr<string>.Valid("Valid");
        Valid(MyStructure.λ)
            .Apply(arg1)
            .Apply(arg2)
            .Should()
            .BeValid(new MyStructure(Arg1: 1, Arg2: "Valid"));

        arg1 = BakeValid<int>.Invalid("bad");
        arg2 = BakeValid<string>.Invalid("worse");
        Valid(MyStructure.λ)
            .Apply(arg1)
            .Apply(arg2)
            .Should()
            .BeInvalid(["bad", "worse"]);
    }

    [Test]
    public void Applying_WithFiveArguments()
    {
        Valid(FiveArgs.λ)
            .Apply(BakeErr<string>.Valid(1))
            .Apply(BakeErr<string>.Valid("two"))
            .Apply(BakeErr<string>.Valid(3m))
            .Apply(BakeErr<string>.Valid(true))
            .Apply(BakeErr<string>.Valid('5'))
            .Should()
            .BeValid(new FiveArgs(A: 1, B: "two", C: 3m, D: true, E: '5'));

        // The errors are collected in argument order, skipping the valid ones.
        Valid(FiveArgs.λ)
            .Apply(BakeValid<int>.Invalid("first"))
            .Apply(BakeErr<string>.Valid("two"))
            .Apply(BakeValid<decimal>.Invalid(["third", "third again"]))
            .Apply(BakeErr<string>.Valid(true))
            .Apply(BakeValid<char>.Invalid("fifth"))
            .Should()
            .BeInvalid(["first", "third", "third again", "fifth"]);
    }

    [Test]
    public void Applying_WhenTheFunctionIsInvalid()
    {
        Validation<Func<int, string, MyStructure>, string> invalidFunc = Invalid("no function");

        invalidFunc
            .Apply(BakeErr<string>.Valid(1))
            .Apply(BakeErr<string>.Valid("Valid"))
            .Should()
            .BeInvalid("no function");

        invalidFunc
            .Apply(BakeValid<int>.Invalid("bad"))
            .Apply(BakeValid<string>.Invalid("worse"))
            .Should()
            .BeInvalid(["no function", "bad", "worse"]);
    }

    [Test]
    public void Applying_AllArgumentsAtOnce()
    {
        Valid(MyStructure.λ)
            .Apply(BakeErr<string>.Valid(1), BakeErr<string>.Valid("Valid"))
            .Should()
            .BeValid(new MyStructure(Arg1: 1, Arg2: "Valid"));

        // The errors are collected in argument order, skipping the valid ones.
        Valid(FiveArgs.λ)
            .Apply(
                BakeValid<int>.Invalid("first"),
                BakeErr<string>.Valid("two"),
                BakeValid<decimal>.Invalid(["third", "third again"]),
                BakeErr<string>.Valid(true),
                BakeValid<char>.Invalid("fifth"))
            .Should()
            .BeInvalid(["first", "third", "third again", "fifth"]);
    }

    [Test]
    public void Applying_SixteenArgumentsAtOnce()
    {
        Valid(SixteenArgs.λ)
            .Apply(
                BakeErr<string>.Valid(1),
                BakeErr<string>.Valid(2),
                BakeErr<string>.Valid(3),
                BakeErr<string>.Valid(4),
                BakeErr<string>.Valid(5),
                BakeErr<string>.Valid(6),
                BakeErr<string>.Valid(7),
                BakeErr<string>.Valid(8),
                BakeErr<string>.Valid(9),
                BakeErr<string>.Valid(10),
                BakeErr<string>.Valid(11),
                BakeErr<string>.Valid(12),
                BakeErr<string>.Valid(13),
                BakeErr<string>.Valid(14),
                BakeErr<string>.Valid(15),
                BakeErr<string>.Valid(16))
            .Should()
            .BeValid(
                new SixteenArgs(
                    A: 1,
                    B: 2,
                    C: 3,
                    D: 4,
                    E: 5,
                    F: 6,
                    G: 7,
                    H: 8,
                    I: 9,
                    J: 10,
                    K: 11,
                    L: 12,
                    M: 13,
                    N: 14,
                    O: 15,
                    P: 16));

        Valid(SixteenArgs.λ)
            .Apply(
                BakeValid<int>.Invalid("first"),
                BakeErr<string>.Valid(2),
                BakeErr<string>.Valid(3),
                BakeErr<string>.Valid(4),
                BakeErr<string>.Valid(5),
                BakeErr<string>.Valid(6),
                BakeErr<string>.Valid(7),
                BakeErr<string>.Valid(8),
                BakeErr<string>.Valid(9),
                BakeErr<string>.Valid(10),
                BakeErr<string>.Valid(11),
                BakeErr<string>.Valid(12),
                BakeErr<string>.Valid(13),
                BakeErr<string>.Valid(14),
                BakeErr<string>.Valid(15),
                BakeValid<int>.Invalid("sixteenth"))
            .Should()
            .BeInvalid(["first", "sixteenth"]);
    }

    [Test]
    public void Applying_AllArgumentsAtOnce_WhenTheFunctionIsInvalid()
    {
        Validation<Func<int, string, MyStructure>, string> invalidFunc = Invalid("no function");

        invalidFunc
            .Apply(BakeErr<string>.Valid(1), BakeErr<string>.Valid("Valid"))
            .Should()
            .BeInvalid("no function");

        invalidFunc
            .Apply(BakeValid<int>.Invalid("bad"), BakeValid<string>.Invalid("worse"))
            .Should()
            .BeInvalid(["no function", "bad", "worse"]);
    }

    [Test]
    public void Applying_ValidArgumentsToAValidFunction()
    {
        Valid(MyStructure.λ)
            .Apply(Valid(1))
            .Apply(Valid("Valid"))
            .Map(s => s.Arg2)
            .Should()
            .Be(Valid("Valid"));
    }

    [Test]
    public void MapInvalid()
    {
        Validation<int, string> validation = Valid(1);
        validation.MapInvalid(e => e.ToUpperInvariant()).Should().BeValid(1);

        validation = Invalid("bad");
        validation.MapInvalid(e => e.ToUpperInvariant()).Should().BeInvalid(["BAD"]);

        validation = Invalid(["bad", "worse"]);
        validation.MapInvalid(e => e.ToUpperInvariant()).Should().BeInvalid(["BAD", "WORSE"]);

        // Errors collected by `Traverse`.
        string[] items = ["a", "bb"];
        var traversed = items.Traverse(e => BakeValid<int>.Invalid(e));
        traversed.MapInvalid(e => e.ToUpperInvariant()).Should().BeInvalid(["A", "BB"]);

        // Errors collected by chained `Apply`. The selector runs once per error, when we call
        // `MapInvalid`, and not again when the assertion reads the errors.
        var calls = 0;
        Valid(MyStructure.λ)
            .Apply(BakeValid<int>.Invalid("bad"))
            .Apply(BakeValid<string>.Invalid("worse"))
            .MapInvalid(e =>
            {
                calls++;
                return e.ToUpperInvariant();
            })
            .Should()
            .BeInvalid(["BAD", "WORSE"]);

        calls.Should().Be(2);
    }

    [Test]
    public void SelectMany_WithProjection()
    {
        var result =
            from a in BakeErr<string>.Valid(1)
            from b in BakeErr<string>.Valid(a + 1)
            select a + b;

        result.Should().BeValid(3);

        var invalid =
            from a in BakeErr<string>.Valid(1)
            from b in BakeValid<int>.Invalid("bad")
            select a + b;

        invalid.Should().BeInvalid("bad");
    }

    [Test]
    public void OkOrElse()
    {
        Validation<int, string> validation = 1;
        validation.OkOrElse(errors => errors.Count).Should().BeOk(1);

        validation = Invalid(["bad", "worse"]);
        validation.OkOrElse(errors => string.Join(", ", errors)).Should().BeErr("bad, worse");
    }

    [Test]
    public void UnwrapAndTryGet()
    {
        Validation<int, string> validation = 1;
        validation.Unwrap().Should().Be(1);
        validation.UnwrapOr(2).Should().Be(1);
        validation.TryGet(out var valid, out var invalid).Should().BeTrue();
        valid.Should().Be(1);
        invalid.Should().BeEmpty();
        validation.Invoking(v => v.UnwrapInvalid()).Should().Throw<InvalidOperationException>();

        validation = Invalid(["bad"]);
        validation.UnwrapInvalid().Should().Equal("bad");
        validation.UnwrapOr(2).Should().Be(2);
        validation.TryGet(out _, out invalid).Should().BeFalse();
        invalid.Should().Equal("bad");
        validation.Invoking(v => v.Unwrap("custom"))
            .Should()
            .Throw<InvalidOperationException>()
            .WithMessage("custom");
    }

    [Test]
    public async Task AsyncMapping()
    {
        Validation<int, string> validation = 1;
        (await validation.MapAsync(v => Task.FromResult(v + 1))).Should().BeValid(2);
        (await validation.FlatMapAsync(v => Task.FromResult(BakeErr<string>.Valid(v + 1))))
            .Should()
            .BeValid(2);
        (await validation.MapErrAsync(e => Task.FromResult(e.Select(x => x.Length))))
            .Should()
            .BeValid(1);

        validation = Invalid(["bad", "worse"]);
        (await validation.MapAsync(v => Task.FromResult(v + 1))).Should().BeInvalid(["bad", "worse"]);
        (await validation.FlatMapAsync(v => Task.FromResult(BakeErr<string>.Valid(v + 1))))
            .Should()
            .BeInvalid(["bad", "worse"]);
        (await validation.MapErrAsync(e => Task.FromResult(e.Select(x => x.Length))))
            .Should()
            .BeInvalid([3, 5]);
    }

    [Lambda]
    public partial record MyStructure(int Arg1, string Arg2);

    [Lambda]
    public partial record FiveArgs(int A, string B, decimal C, bool D, char E);

    [Lambda]
    public partial record SixteenArgs(
        int A,
        int B,
        int C,
        int D,
        int E,
        int F,
        int G,
        int H,
        int I,
        int J,
        int K,
        int L,
        int M,
        int N,
        int O,
        int P);
}
