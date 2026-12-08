using FluentAssertions;
using FxKit.Testing.FluentAssertions;

namespace FxKit.Tests.UnitTests.Result;

public class TaskResultMonadTests
{
    [Test]
    public async Task SelectMany_FlatMapsCorrectly()
    {
        var ok = Result<int, string>.Ok(4).ToTask();
        var err = Result<int, string>.Err("E").ToTask();

        // Mapping to same variant.
        await ok.SelectMany(x => Result<int, string>.Ok(x + 1).ToTask()).Should().BeOk(5);
        await err.SelectMany(x => Result<int, string>.Ok(x + 1).ToTask()).Should().BeErr("E");

        // Mapping to different variant.
        await ok.SelectMany(_ => Result<int, string>.Err("E").ToTask()).Should().BeErr("E");
        await err.SelectMany(x => Result<int, string>.Ok(x + 1).ToTask()).Should().BeErr("E");
    }

    [Test]
    public async Task SelectMany_WithProjection_FlatMapsCorrectly()
    {
        var okOne = Result<int, string>.Ok(4).ToTask();
        var okTwo = Result<int, string>.Ok(4).ToTask();
        var err = Result<int, string>.Err("E").ToTask();

        var resOne =
            from a in okOne
            from b in okTwo
            select a + b;

        await resOne.Should().BeOk(8);

        var resTwo =
            from a in okOne
            from b in err
            select a + b;

        await resTwo.Should().BeErr("E");
    }

    [Test]
    public async Task SelectMany_WithProjection_WhenSelectingTask_FlatMapsCorrectly()
    {
        var okOne = Result<int, string>.Ok(4).ToTask();
        var okTwo = Result<int, string>.Ok(4).ToTask();
        var err = Result<int, string>.Err("E").ToTask();

        var resOne =
            from a in okOne
            from b in okTwo
            select (a + b).ToTask();

        await resOne.Should().BeOk(8);

        var resTwo =
            from a in okOne
            from b in err
            select (a + b).ToTask();

        await resTwo.Should().BeErr("E");
    }

    [Test]
    public async Task SelectMany_WhenSelectingSyncResult_FlatMapsCorrectly()
    {
        var ok = Result<int, string>.Ok(4).ToTask();
        var err = Result<int, string>.Err("E").ToTask();

        await ok.SelectMany(x => Result<int, string>.Ok(x + 1)).Should().BeOk(5);
        await ok.SelectMany(_ => Result<int, string>.Err("Sel")).Should().BeErr("Sel");
        await err.SelectMany(x => Result<int, string>.Ok(x + 1)).Should().BeErr("E");
    }

    [Test]
    public async Task SelectMany_WithProjection_WhenSelectingSyncResult_FlatMapsCorrectly()
    {
        var okOne = Result<int, string>.Ok(4).ToTask();
        var errOne = Result<int, string>.Err("E1").ToTask();

        // A query that mixes an async step with sync steps.
        var resOne =
            from a in okOne
            from b in Result<int, string>.Ok(a * 2)
            from c in Result<int, string>.Ok(b + 1)
            select a + b + c;

        await resOne.Should().BeOk(4 + 8 + 9);

        var resTwo =
            from a in okOne
            from b in Result<int, string>.Err("E2")
            select a + b;

        await resTwo.Should().BeErr("E2");

        var resThree =
            from a in errOne
            from b in Result<int, string>.Err("E2")
            select a + b;

        await resThree.Should().BeErr("E1");
    }

    [Test]
    public async Task SelectMany_WhenSourceIsSyncResult_FlatMapsCorrectly()
    {
        var ok = Result<int, string>.Ok(4);
        var err = Result<int, string>.Err("E");

        await ok.SelectMany(x => Result<int, string>.Ok(x + 1).ToTask()).Should().BeOk(5);
        await ok.SelectMany(_ => Result<int, string>.Err("Sel").ToTask()).Should().BeErr("Sel");
        await err.SelectMany(x => Result<int, string>.Ok(x + 1).ToTask()).Should().BeErr("E");
    }

    [Test]
    public async Task SelectMany_WithProjection_WhenSourceIsSyncResult_FlatMapsCorrectly()
    {
        var okOne = Result<int, string>.Ok(4);
        var errOne = Result<int, string>.Err("E1");

        // A query that starts with sync steps and continues with an async one.
        var resOne =
            from a in okOne
            from b in Result<int, string>.Ok(a * 2)
            from c in Result<int, string>.Ok(b + 1).ToTask()
            select a + b + c;

        await resOne.Should().BeOk(4 + 8 + 9);

        var resTwo =
            from a in okOne
            from b in Result<int, string>.Err("E2").ToTask()
            select a + b;

        await resTwo.Should().BeErr("E2");

        var resThree =
            from a in errOne
            from b in Result<int, string>.Err("E2").ToTask()
            select a + b;

        await resThree.Should().BeErr("E1");
    }

    [Test]
    public async Task SelectMany_WithAsyncProjection_AfterASyncStep_FlatMapsCorrectly()
    {
        var saves = 0;

        Task<int> SaveAsync(int value)
        {
            saves++;
            return Task.FromResult(value);
        }

        // A query over a Task of Result, with a sync last step.
        var resOne =
            from a in Result<int, string>.Ok(4).ToTask()
            from b in Result<int, string>.Ok(a * 2)
            select SaveAsync(a + b);

        await resOne.Should().BeOk(12);

        // A query that starts with a sync Result, with an async last step.
        var resTwo =
            from a in Result<int, string>.Ok(4)
            from b in Result<int, string>.Ok(a * 2).ToTask()
            select SaveAsync(a + b);

        await resTwo.Should().BeOk(12);

        // A query that's sync up to the select still returns a Task of Result.
        Task<Result<int, string>> resThree =
            from a in Result<int, string>.Ok(4)
            from b in Result<int, string>.Ok(a * 2)
            select SaveAsync(a + b);

        await resThree.Should().BeOk(12);

        // When a step fails, we don't run the select.
        var resFour =
            from a in Result<int, string>.Ok(4).ToTask()
            from b in Result<int, string>.Err("E2")
            select SaveAsync(a + b);

        await resFour.Should().BeErr("E2");

        var resFive =
            from a in Result<int, string>.Err("E1")
            from b in Result<int, string>.Ok(a * 2).ToTask()
            select SaveAsync(a + b);

        await resFive.Should().BeErr("E1");

        var resSix =
            from a in Result<int, string>.Ok(4)
            from b in Result<int, string>.Err("E2")
            select SaveAsync(a + b);

        await resSix.Should().BeErr("E2");
        saves.Should().Be(3);
    }
}
