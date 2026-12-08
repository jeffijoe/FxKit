using BenchmarkDotNet.Attributes;

namespace FxKit.Benchmarks.SubmitExpenseReport;

/// <summary>
///     Compares 4 ways to write the same "submit expense report" command handler.
/// </summary>
[MemoryDiagnoser]
public class SubmitExpenseReportBenchmarks
{
    private static readonly SubmitCommand Command = new(
        new ExpenseReportId(Guid.NewGuid()),
        FakeSetup.CurrentRevision,
        new Actor(Guid.NewGuid()));

    private FxKitLinqHandler         linq            = null!;
    private FxKitLinqNoToTaskHandler linqNoToTask    = null!;
    private FxKitImperativeHandler   fxKitImperative = null!;
    private PlainHandler             plain           = null!;

    [Params(Scenario.Success, Scenario.NotFound, Scenario.SaveConflict)]
    public Scenario Scenario { get; set; }

    [Params(false, true)]
    public bool Yield { get; set; }

    [Benchmark(Baseline = true)]
    public Task<PlainOutcome> Plain() => plain.HandleAsync(Command);

    [Benchmark]
    public Task<Result<Saved, SubmitCommandProblem>> FxKitImperative() =>
        fxKitImperative.HandleAsync(Command);

    [Benchmark]
    public Task<Result<Saved, SubmitCommandProblem>> FxKitLinq() => linq.HandleAsync(Command);

    [Benchmark]
    public Task<Result<Saved, SubmitCommandProblem>> FxKitLinqNoToTask() =>
        linqNoToTask.HandleAsync(Command);

    [GlobalSetup]
    public void Setup()
    {
        var setup = new FakeSetup(Scenario, Yield);
        var policies = new Policies(setup);
        linq = new FxKitLinqHandler(new FxKitRepository(setup), policies, TimeProvider.System);
        linqNoToTask = new FxKitLinqNoToTaskHandler(
            new FxKitRepository(setup),
            policies,
            TimeProvider.System);
        fxKitImperative = new FxKitImperativeHandler(
            new FxKitRepository(setup),
            policies,
            TimeProvider.System);
        plain = new PlainHandler(new PlainRepository(setup), policies, TimeProvider.System);

        // Make sure all handlers agree before we time them.
        var expectOk = Scenario == Scenario.Success;
        var linqOk = linq.HandleAsync(Command).GetAwaiter().GetResult().IsOk;
        var linqNoToTaskOk = linqNoToTask.HandleAsync(Command).GetAwaiter().GetResult().IsOk;
        var fxKitImperativeOk = fxKitImperative.HandleAsync(Command).GetAwaiter().GetResult().IsOk;
        var plainOk = plain.HandleAsync(Command).GetAwaiter().GetResult().Saved is not null;
        if (linqOk != expectOk ||
            linqNoToTaskOk != expectOk ||
            fxKitImperativeOk != expectOk ||
            plainOk != expectOk)
        {
            throw new InvalidOperationException(
                $"Handlers disagree for {Scenario}: linq={linqOk}, linqNoToTask={linqNoToTaskOk}, " +
                $"fxKitImperative={fxKitImperativeOk}, plain={plainOk}");
        }
    }
}
