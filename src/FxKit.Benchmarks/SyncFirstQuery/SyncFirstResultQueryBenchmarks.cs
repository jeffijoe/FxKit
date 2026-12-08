using BenchmarkDotNet.Attributes;

namespace FxKit.Benchmarks.SyncFirstQuery;

/// <summary>
///     Compares a <c>Result</c> query that starts with a sync step and continues with async ones,
///     with and without lifting the first step with <c>ToTask()</c>.
/// </summary>
[MemoryDiagnoser]
public class SyncFirstResultQueryBenchmarks
{
    private Store  store = null!;
    private string input = null!;

    /// <summary>
    ///     When it's false, the first step fails, so the query skips the rest.
    /// </summary>
    [Params(true, false)]
    public bool FirstStepOk { get; set; }

    /// <summary>
    ///     When it's set, the async steps await <see cref="Task.Yield" />, so they really suspend.
    /// </summary>
    [Params(false, true)]
    public bool Yield { get; set; }

    [Benchmark(Baseline = true)]
    public Task<Result<int, string>> WithToTask() =>
        from quantity in Parse(input).ToTask()
        from price in store.GetPriceAsync(quantity)
        from total in Multiply(price, quantity)
        from saved in store.SaveAsync(total)
        select saved;

    [Benchmark]
    public Task<Result<int, string>> WithoutToTask() =>
        from quantity in Parse(input)
        from price in store.GetPriceAsync(quantity)
        from total in Multiply(price, quantity)
        from saved in store.SaveAsync(total)
        select saved;

    [GlobalSetup]
    public void Setup()
    {
        store = new Store(Yield);
        input = FirstStepOk ? "3" : "three";

        // Make sure both queries agree before we time them.
        var withToTask = WithToTask().GetAwaiter().GetResult();
        var withoutToTask = WithoutToTask().GetAwaiter().GetResult();
        if (!withToTask.Equals(withoutToTask) || withToTask.IsOk != FirstStepOk)
        {
            throw new InvalidOperationException(
                $"Queries disagree: withToTask={withToTask}, withoutToTask={withoutToTask}");
        }
    }

    private static Result<int, string> Parse(string text) =>
        int.TryParse(text, out var value) ? Ok<int, string>(value) : Err<int, string>("Not a number");

    private static Result<int, string> Multiply(int price, int quantity) =>
        price * quantity is var total and > 0
            ? Ok<int, string>(total)
            : Err<int, string>("Total must be positive");

    private sealed class Store(bool yield)
    {
        public async Task<Result<int, string>> GetPriceAsync(int quantity)
        {
            if (yield)
            {
                await Task.Yield();
            }

            return Ok<int, string>(quantity * 10);
        }

        public async Task<Result<int, string>> SaveAsync(int total)
        {
            if (yield)
            {
                await Task.Yield();
            }

            return Ok<int, string>(total);
        }
    }
}
