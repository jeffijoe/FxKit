using FluentAssertions;
using FxKit.Testing.FluentAssertions;

namespace FxKit.Tests.UnitTests.Option;

/// <summary>
///     Monadic API tests for a Task of Option of T.
/// </summary>
public class TaskOptionMonadTests
{
    #region LINQ

    [Test]
    public async Task SelectMany_FlatMapsCorrectly()
    {
        await Option<int>.Some(3).ToTask().SelectMany(x => Some(x + 1).ToTask()).Should().BeSome(4);
        await Option<int>.Some(3).ToTask().SelectMany(_ => Option<int>.None.ToTask()).Should().BeNone();
        await Option<int>.None.ToTask().SelectMany(x => Some(x + 1).ToTask()).Should().BeNone();
    }

    [Test]
    public async Task SelectMany_WithCollectionSelector_FlatMapsCorrectly()
    {
        var optionOne = Some(3).ToTask();
        var optionTwo = Some(1).ToTask();
        var none = Option<int>.None.ToTask();

        var resultOne =
            from v1 in optionOne
            from v2 in optionTwo
            select v1 + v2;

        await resultOne.Should().BeSome(4);

        var resultTwo =
            from v1 in none
            from v2 in optionTwo
            select v1 + v2;

        await resultTwo.Should().BeNone();
    }

    [Test]
    public async Task SelectMany_WhenSelectingSyncOption_FlatMapsCorrectly()
    {
        await Option<int>.Some(3).ToTask().SelectMany(x => Some(x + 1)).Should().BeSome(4);
        await Option<int>.Some(3).ToTask().SelectMany(_ => Option<int>.None).Should().BeNone();
        await Option<int>.None.ToTask().SelectMany(x => Some(x + 1)).Should().BeNone();
    }

    [Test]
    public async Task SelectMany_WithCollectionSelector_WhenSelectingSyncOption_FlatMapsCorrectly()
    {
        var resultOne =
            from v1 in Some(3).ToTask()
            from v2 in Some(v1 + 1)
            select v1 + v2;

        await resultOne.Should().BeSome(7);

        var resultTwo =
            from v1 in Some(3).ToTask()
            from v2 in Option<int>.None
            select v1 + v2;

        await resultTwo.Should().BeNone();
    }

    [Test]
    public async Task SelectMany_WhenSourceIsSyncOption_FlatMapsCorrectly()
    {
        await Some(3).SelectMany(x => Some(x + 1).ToTask()).Should().BeSome(4);
        await Some(3).SelectMany(_ => Option<int>.None.ToTask()).Should().BeNone();
        await Option<int>.None.SelectMany(x => Some(x + 1).ToTask()).Should().BeNone();
    }

    [Test]
    public async Task SelectMany_WithCollectionSelector_WhenSourceIsSyncOption_FlatMapsCorrectly()
    {
        var resultOne =
            from v1 in Some(3)
            from v2 in Some(v1 + 1).ToTask()
            select v1 + v2;

        await resultOne.Should().BeSome(7);

        var resultTwo =
            from v1 in Some(3)
            from v2 in Option<int>.None.ToTask()
            select v1 + v2;

        await resultTwo.Should().BeNone();

        var resultThree =
            from v1 in Option<int>.None
            from v2 in Some(v1 + 1).ToTask()
            select v1 + v2;

        await resultThree.Should().BeNone();
    }

    [Test]
    public async Task SelectMany_WithAsyncProjection_FlatMapsCorrectly()
    {
        var saves = 0;

        Task<int> SaveAsync(int value)
        {
            saves++;
            return Task.FromResult(value);
        }

        var resultOne =
            from v1 in Some(3).ToTask()
            from v2 in Some(v1 + 1).ToTask()
            select SaveAsync(v1 + v2);

        await resultOne.Should().BeSome(7);

        var resultTwo =
            from v1 in Some(3).ToTask()
            from v2 in Some(v1 + 1)
            select SaveAsync(v1 + v2);

        await resultTwo.Should().BeSome(7);

        var resultThree =
            from v1 in Some(3)
            from v2 in Some(v1 + 1).ToTask()
            select SaveAsync(v1 + v2);

        await resultThree.Should().BeSome(7);

        // A query that's sync up to the select still returns a Task of Option.
        var resultFour =
            from v1 in Some(3)
            from v2 in Some(v1 + 1)
            select SaveAsync(v1 + v2);

        await resultFour.Should().BeSome(7);

        // When a step is None, we don't run the select.
        var resultFive =
            from v1 in Some(3).ToTask()
            from v2 in Option<int>.None
            select SaveAsync(v1 + v2);

        await resultFive.Should().BeNone();

        var resultSix =
            from v1 in Option<int>.None
            from v2 in Some(v1 + 1)
            select SaveAsync(v1 + v2);

        await resultSix.Should().BeNone();
        saves.Should().Be(4);
    }

    #endregion
}
