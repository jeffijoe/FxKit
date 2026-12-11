using FluentAssertions;
using FxKit.Testing.FluentAssertions;

namespace FxKit.Tests.UnitTests.Result;

public class ResultNeverTests
{
    [Test]
    public void ImplicitConversion_WidensTheErrorType()
    {
        Result<int, string> ok = Result<int, Never>.Ok(5);
        Result<int, string> err = Result<Never, string>.Err("E");

        ok.Should().BeOk(5);
        err.Should().BeErr("E");
    }

    [Test]
    public void ImplicitConversion_KeepsADefaultResultDefault()
    {
        Result<int, string> fromOk = default(Result<int, Never>);
        Result<int, string> fromErr = default(Result<Never, string>);

        fromOk.Should().Be(default);
        fromErr.Should().Be(default);
    }

    [Test]
    public void OkAndErr_WithOneTypeArgument_WidenToAnyResult()
    {
        Result<int, string> ok = Ok(5);
        Result<int, string> err = Err("E");
        Result<int, string> Pick(bool valid) => valid ? Ok(5) : Err("E");

        ok.Should().BeOk(5);
        err.Should().BeErr("E");
        Pick(true).Should().BeOk(5);
        Pick(false).Should().BeErr("E");
    }

    [Test]
    public async Task MapOk_BindsAPlainTaskIntoAnyErrorType()
    {
        var resOne =
            from a in Result<int, string>.Ok(4)
            from b in Task.FromResult(a * 2).Map(Ok)
            select a + b;

        await resOne.Should().BeOk(12);

        var resTwo = Result<int, string>.Ok(4).FlatMap(a => Ok(a * 2));

        resTwo.Should().BeOk(8);
    }

    [Test]
    public void IntoOk_ReturnsTheValue()
    {
        Result<int, Never>.Ok(5).IntoOk().Should().Be(5);
        default(Result<int, Never>).Invoking(r => r.IntoOk())
            .Should()
            .Throw<InvalidOperationException>();
    }

    [Test]
    public void IntoErr_ReturnsTheError()
    {
        Result<Never, string>.Err("E").IntoErr().Should().Be("E");
        default(Result<Never, string>).Invoking(r => r.IntoErr())
            .Should()
            .Throw<InvalidOperationException>();
    }

    [Test]
    public async Task IntoOkT_ReturnsTheValueOfATask()
    {
        var value = await Result<int, Never>.Ok(5).ToTask().IntoOkT();

        value.Should().Be(5);
    }

    [Test]
    public async Task ResultOkAndErr_WidenToAnyResult()
    {
        Result<int, string> ok = FxKit.Result.Ok(5);
        Result<int, string> err = FxKit.Result.Err("E");

        ok.Should().BeOk(5);
        err.Should().BeErr("E");
        await Task.FromResult(5).Map(FxKit.Result.Ok).Should().BeOk(5);
    }

    [Test]
    public void SelectMany_WhenSyncStepCantFail_BindsIntoAnyErrorType()
    {
        var resOne =
            from a in Result<int, string>.Ok(4)
            from b in Result<int, Never>.Ok(a * 2)
            select a + b;

        resOne.Should().BeOk(12);

        var resTwo =
            from a in Result<int, string>.Err("E")
            from b in Result<int, Never>.Ok(a * 2)
            select a + b;

        resTwo.Should().BeErr("E");
    }

    [Test]
    public async Task SelectMany_WhenAsyncStepCantFail_BindsIntoAnyErrorType()
    {
        var calls = 0;

        Task<int> DoubleAsync(int value)
        {
            calls++;
            return Task.FromResult(value * 2);
        }

        // A query over a Task of Result.
        var resOne =
            from a in Result<int, string>.Ok(4).ToTask()
            from b in DoubleAsync(a).Map(Ok)
            select a + b;

        await resOne.Should().BeOk(12);

        // A query that starts with a sync Result.
        var resTwo =
            from a in Result<int, string>.Ok(4)
            from b in DoubleAsync(a).Map(Ok)
            select a + b;

        await resTwo.Should().BeOk(12);

        // A sync step that can't fail, in a query over a Task of Result.
        var resThree =
            from a in Result<int, string>.Ok(4).ToTask()
            from b in Result<int, Never>.Ok(a * 2)
            select a + b;

        await resThree.Should().BeOk(12);

        // When the query has already failed, we don't run the step.
        var resFour =
            from a in Result<int, string>.Err("E").ToTask()
            from b in DoubleAsync(a).Map(Ok)
            select a + b;

        await resFour.Should().BeErr("E");

        var resFive =
            from a in Result<int, string>.Err("E")
            from b in DoubleAsync(a).Map(Ok)
            select a + b;

        await resFive.Should().BeErr("E");
        calls.Should().Be(2);
    }

    [Test]
    public async Task SelectMany_WhenTheQueryCantFailEither_Binds()
    {
        // Both the overloads for steps that can't fail and the regular ones match here, so this checks that C# can
        // pick one.
        var resOne =
            from a in Result<int, Never>.Ok(4)
            from b in Result<int, Never>.Ok(a * 2)
            select a + b;

        resOne.Should().BeOk(12);

        var resTwo =
            from a in Result<int, Never>.Ok(4).ToTask()
            from b in Task.FromResult(a * 2).Map(Ok)
            select a + b;

        await resTwo.Should().BeOk(12);
    }

    [Test]
    public async Task SelectMany_WithAsyncProjection_AfterAStepThatCantFail_FlatMapsCorrectly()
    {
        var saves = 0;

        Task<int> SaveAsync(int value)
        {
            saves++;
            return Task.FromResult(value);
        }

        var resOne =
            from a in Result<int, string>.Ok(4).ToTask()
            from b in Task.FromResult(a * 2).Map(Ok)
            select SaveAsync(a + b);

        await resOne.Should().BeOk(12);

        var resTwo =
            from a in Result<int, string>.Ok(4).ToTask()
            from b in Result<int, Never>.Ok(a * 2)
            select SaveAsync(a + b);

        await resTwo.Should().BeOk(12);

        var resThree =
            from a in Result<int, string>.Ok(4)
            from b in Task.FromResult(a * 2).Map(Ok)
            select SaveAsync(a + b);

        await resThree.Should().BeOk(12);

        Task<Result<int, string>> resFour =
            from a in Result<int, string>.Ok(4)
            from b in Result<int, Never>.Ok(a * 2)
            select SaveAsync(a + b);

        await resFour.Should().BeOk(12);

        // When the query has already failed, we don't run the select.
        var resFive =
            from a in Result<int, string>.Err("E")
            from b in Result<int, Never>.Ok(a * 2)
            select SaveAsync(a + b);

        await resFive.Should().BeErr("E");
        saves.Should().Be(4);
    }

    [Test]
    public void FlatMap_WhenStepCantFail_BindsIntoAnyErrorType()
    {
        var calls = 0;

        Result<int, Never> Double(int value)
        {
            calls++;
            return Result<int, Never>.Ok(value * 2);
        }

        Result<int, string>.Ok(4).FlatMap(Double).Should().BeOk(8);
        Result<int, string>.Err("E").FlatMap(Double).Should().BeErr("E");

        // Both this overload and the regular one match here, so this checks that C# can pick one.
        Result<int, Never>.Ok(4).FlatMap(Double).Should().BeOk(8);
        calls.Should().Be(2);
    }

    [Test]
    public async Task FlatMapAsync_WhenStepCantFail_BindsIntoAnyErrorType()
    {
        var calls = 0;

        Task<Result<int, Never>> DoubleAsync(int value)
        {
            calls++;
            return Task.FromResult(value * 2).Map(Ok);
        }

        await Result<int, string>.Ok(4).FlatMapAsync(DoubleAsync).Should().BeOk(8);
        await Result<int, string>.Err("E").FlatMapAsync(DoubleAsync).Should().BeErr("E");
        await Result<int, Never>.Ok(4).FlatMapAsync(DoubleAsync).Should().BeOk(8);
        calls.Should().Be(2);
    }

    [Test]
    public async Task FlatMapT_WhenStepCantFail_BindsIntoAnyErrorType()
    {
        Result<int, Never> Double(int value) => Result<int, Never>.Ok(value * 2);

        await Result<int, string>.Ok(4).ToTask().FlatMapT(Double).Should().BeOk(8);
        await Result<int, string>.Err("E").ToTask().FlatMapT(Double).Should().BeErr("E");
    }
}
