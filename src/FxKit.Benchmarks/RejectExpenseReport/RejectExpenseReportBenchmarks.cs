using BenchmarkDotNet.Attributes;

namespace FxKit.Benchmarks.RejectExpenseReport;

public enum RejectScenario
{
    /// <summary>
    ///     A different user rejects the report.
    /// </summary>
    Success,

    /// <summary>
    ///     The submitter tries to reject their own report.
    /// </summary>
    SelfReview
}

/// <summary>
///     Compares 3 ways to write a sync domain method that returns a <c>Result</c>.
/// </summary>
[MemoryDiagnoser]
public class RejectExpenseReportBenchmarks
{
    private static readonly UserId         Submitter = new(Guid.NewGuid());
    private static readonly UserId         Reviewer  = new(Guid.NewGuid());
    private static readonly DateTimeOffset Now       = DateTimeOffset.UnixEpoch;

    private readonly ExpenseReport report = new(Submitter);
    private          UserId        rejectedBy;

    [Params(RejectScenario.Success, RejectScenario.SelfReview)]
    public RejectScenario Scenario { get; set; }

    [Benchmark(Baseline = true)]
    public PlainReviewProblem? Plain() => report.RejectPlain(rejectedBy, "Missing receipts", Now);

    [Benchmark]
    public Result<Unit, ReviewProblem> FxKitTryGet() =>
        report.RejectWithTryGet(rejectedBy, "Missing receipts", Now);

    [Benchmark]
    public Result<Unit, ReviewProblem> FxKitChain() =>
        report.RejectWithChain(rejectedBy, "Missing receipts", Now);

    [GlobalSetup]
    public void Setup()
    {
        rejectedBy = Scenario == RejectScenario.Success ? Reviewer : Submitter;

        // Make sure all 3 agree before we time them.
        var expectOk = Scenario == RejectScenario.Success;
        var plainOk = Plain() is null;
        var tryGetOk = FxKitTryGet().IsOk;
        var chainOk = FxKitChain().IsOk;
        report.Reset();
        if (plainOk != expectOk || tryGetOk != expectOk || chainOk != expectOk)
        {
            throw new InvalidOperationException(
                $"Methods disagree for {Scenario}: plain={plainOk}, tryGet={tryGetOk}, chain={chainOk}");
        }
    }
}
