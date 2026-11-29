using FxKit.CompilerServices;

namespace FxKit.Benchmarks.RejectExpenseReport;

// A trimmed-down copy of an expense report aggregate from a real app. `Reject` is written
// 3 ways that do the same checks and record the same event.

public readonly record struct UserId(Guid Value);

public enum ReportStatus
{
    Draft,
    Submitted,
    Rejected
}

public sealed record ExpenseReportRejected(UserId RejectedBy, string Reason, DateTimeOffset RejectedAt);

[Union]
public partial record ReviewProblem
{
    partial record NotSubmitted(ReportStatus Status);

    partial record SelfReview;
}

/// <summary>
///     Problems with reviewing, as a plain enum.
/// </summary>
public enum PlainReviewProblem
{
    NotSubmitted,
    SelfReview
}

public sealed class ExpenseReport(UserId submitterId)
{
    private readonly List<object> events = new(capacity: 4);

    public ReportStatus Status { get; private set; } = ReportStatus.Submitted;

    /// <summary>
    ///     The way the real aggregate is written.
    /// </summary>
    public Result<Unit, ReviewProblem> RejectWithChain(
        UserId rejectedBy,
        string reason,
        DateTimeOffset rejectedAt) =>
        CanReview(rejectedBy)
            .Do(_ => Record(new ExpenseReportRejected(rejectedBy, reason, rejectedAt)));

    /// <summary>
    ///     Same FxKit types, with <c>TryGet</c> and an early return.
    /// </summary>
    public Result<Unit, ReviewProblem> RejectWithTryGet(
        UserId rejectedBy,
        string reason,
        DateTimeOffset rejectedAt)
    {
        if (!CanReview(rejectedBy).TryGet(out _, out var problem))
        {
            return problem;
        }

        Record(new ExpenseReportRejected(rejectedBy, reason, rejectedAt));
        return Unit.Default;
    }

    /// <summary>
    ///     No FxKit at all. Returns <c>null</c> on success.
    /// </summary>
    public PlainReviewProblem? RejectPlain(UserId rejectedBy, string reason, DateTimeOffset rejectedAt)
    {
        if (CanReviewPlain(rejectedBy) is { } problem)
        {
            return problem;
        }

        Record(new ExpenseReportRejected(rejectedBy, reason, rejectedAt));
        return null;
    }

    /// <summary>
    ///     Resets the report so the next run starts from the same state.
    /// </summary>
    public void Reset()
    {
        events.Clear();
        Status = ReportStatus.Submitted;
    }

    private Result<Unit, ReviewProblem> CanReview(UserId reviewerId)
    {
        if (Status != ReportStatus.Submitted)
        {
            return ReviewProblem.NotSubmitted.Of(Status);
        }

        return reviewerId == submitterId
            ? ReviewProblem.SelfReview.Of()
            : Unit.Default;
    }

    private PlainReviewProblem? CanReviewPlain(UserId reviewerId)
    {
        if (Status != ReportStatus.Submitted)
        {
            return PlainReviewProblem.NotSubmitted;
        }

        return reviewerId == submitterId ? PlainReviewProblem.SelfReview : null;
    }

    private void Record(ExpenseReportRejected fact)
    {
        // We don't change the status, so every run of the benchmark can reject again.
        events.Add(fact);
        if (events.Count > 2)
        {
            events.Clear();
        }
    }
}
