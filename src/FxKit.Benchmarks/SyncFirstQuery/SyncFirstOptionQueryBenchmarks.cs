using BenchmarkDotNet.Attributes;

namespace FxKit.Benchmarks.SyncFirstQuery;

/// <summary>
///     Compares an <c>Option</c> query that starts with a sync step and continues with async ones,
///     with and without lifting the first step with <c>ToTask()</c>.
/// </summary>
[MemoryDiagnoser]
public class SyncFirstOptionQueryBenchmarks
{
    private Store  store = null!;
    private string input = null!;

    /// <summary>
    ///     When it's false, the first step returns <c>None</c>, so the query skips the rest.
    /// </summary>
    [Params(true, false)]
    public bool FirstStepSome { get; set; }

    /// <summary>
    ///     When it's set, the async steps await <see cref="Task.Yield" />, so they really suspend.
    /// </summary>
    [Params(false, true)]
    public bool Yield { get; set; }

    [Benchmark(Baseline = true)]
    public Task<Option<int>> WithToTask() =>
        from quantity in Parse(input).ToTask()
        from price in store.FindPriceAsync(quantity)
        from total in Multiply(price, quantity)
        from saved in store.SaveAsync(total)
        select saved;

    [Benchmark]
    public Task<Option<int>> WithoutToTask() =>
        from quantity in Parse(input)
        from price in store.FindPriceAsync(quantity)
        from total in Multiply(price, quantity)
        from saved in store.SaveAsync(total)
        select saved;

    [GlobalSetup]
    public void Setup()
    {
        store = new Store(Yield);
        input = FirstStepSome ? "3" : "three";

        // Make sure both queries agree before we time them.
        var withToTask = WithToTask().GetAwaiter().GetResult();
        var withoutToTask = WithoutToTask().GetAwaiter().GetResult();
        if (!withToTask.Equals(withoutToTask) || withToTask.IsSome != FirstStepSome)
        {
            throw new InvalidOperationException(
                $"Queries disagree: withToTask={withToTask}, withoutToTask={withoutToTask}");
        }
    }

    private static Option<int> Parse(string text) =>
        int.TryParse(text, out var value) ? Some(value) : Option<int>.None;

    private static Option<int> Multiply(int price, int quantity) =>
        price * quantity is var total and > 0 ? Some(total) : Option<int>.None;

    private sealed class Store(bool yield)
    {
        public async Task<Option<int>> FindPriceAsync(int quantity)
        {
            if (yield)
            {
                await Task.Yield();
            }

            return Some(quantity * 10);
        }

        public async Task<Option<int>> SaveAsync(int total)
        {
            if (yield)
            {
                await Task.Yield();
            }

            return Some(total);
        }
    }
}
