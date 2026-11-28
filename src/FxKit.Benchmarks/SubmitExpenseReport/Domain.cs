using FxKit.CompilerServices;

namespace FxKit.Benchmarks.SubmitExpenseReport;

// A trimmed-down copy of the expense report domain from a real app, so the handlers
// do the same kind of work: load, check a policy, check a revision, run a domain
// method, save, and record a metric.

public readonly record struct ExpenseReportId(Guid Value);

public readonly record struct Revision(long Value);

public readonly record struct Actor(Guid UserId);

public sealed record Saved(Revision NewRevision);

public sealed record SaveConflict(Revision CurrentRevision);

public sealed record Retrieved(ExpenseReport Report, Revision Revision);

public enum SubmitProblem
{
    NotDraft,
    NoLineItems
}

public enum ReportStatus
{
    Draft,
    Submitted,
    Approved
}

public sealed class ExpenseReport(ExpenseReportId id, decimal total, int lineItemCount)
{
    public ExpenseReportId Id { get; } = id;

    public decimal Total { get; } = total;

    public ReportStatus Status { get; private set; } = ReportStatus.Draft;

    public DateTimeOffset? SubmittedAt { get; private set; }

    /// <summary>
    ///     The FxKit flavor of the domain method.
    /// </summary>
    public Result<Unit, SubmitProblem> Submit(DateTimeOffset submittedAt, decimal autoApprovalLimit) =>
        TrySubmit(submittedAt, autoApprovalLimit) is { } problem ? problem : Unit.Default;

    /// <summary>
    ///     The plain flavor of the domain method. Returns <c>null</c> on success.
    /// </summary>
    public SubmitProblem? TrySubmit(DateTimeOffset submittedAt, decimal autoApprovalLimit)
    {
        if (Status != ReportStatus.Draft)
        {
            return SubmitProblem.NotDraft;
        }

        if (lineItemCount == 0)
        {
            return SubmitProblem.NoLineItems;
        }

        SubmittedAt = submittedAt;
        Status = Total <= autoApprovalLimit ? ReportStatus.Approved : ReportStatus.Submitted;
        return null;
    }
}

public static class ExpenseReportMetrics
{
    private static long submitted;

    public static Unit RecordSubmitted(ExpenseReport report)
    {
        Interlocked.Increment(ref submitted);
        return Unit.Default;
    }
}

/// <summary>
///     Problems with submitting, as an FxKit union.
/// </summary>
[Union]
public partial record SubmitCommandProblem
{
    partial record NotFound(ExpenseReportId Id);

    partial record Denied;

    partial record RevisionMismatch(Revision CurrentRevision);

    partial record NotAllowed(SubmitProblem Problem);
}

/// <summary>
///     Problems with submitting, as a hand-written record hierarchy.
/// </summary>
public abstract record PlainSubmitProblem
{
    public sealed record NotFound(ExpenseReportId Id) : PlainSubmitProblem;

    public sealed record Denied : PlainSubmitProblem;

    public sealed record RevisionMismatch(Revision CurrentRevision) : PlainSubmitProblem;

    public sealed record NotAllowed(SubmitProblem Problem) : PlainSubmitProblem;
}

/// <summary>
///     The outcome of the plain handler. Exactly one of the two is set.
/// </summary>
public readonly record struct PlainOutcome(Saved? Saved, PlainSubmitProblem? Problem);
