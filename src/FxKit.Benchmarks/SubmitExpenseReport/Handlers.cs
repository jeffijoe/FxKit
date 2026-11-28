namespace FxKit.Benchmarks.SubmitExpenseReport;

public sealed record SubmitCommand(ExpenseReportId Id, Revision ExpectedRevision, Actor Actor);

/// <summary>
///     Railway style with LINQ query syntax, the way the real handler is written.
/// </summary>
public sealed class FxKitLinqHandler(
    FxKitRepository repository,
    Policies policies,
    TimeProvider clock)
{
    private const decimal AutoApprovalLimit = 500m;

    public Task<Result<Saved, SubmitCommandProblem>> HandleAsync(
        SubmitCommand command,
        CancellationToken ct = default) =>
        // Retrieve the report.
        from retrieved in repository.GetAsync(command.Id, ct)
            .OkOrElseT(() => SubmitCommandProblem.NotFound.Of(command.Id))
        let report = retrieved.Report

        // Only the submitter can submit it.
        from _1 in policies.CanEditAsync(command.Actor, report)
            .Map(Result.RequireTrue)
            .MapErrT(_ => SubmitCommandProblem.Denied.Of())

        // The submitter must have seen the latest revision.
        from _2 in Result.RequireTrue(retrieved.Revision == command.ExpectedRevision)
            .MapErr(_ => SubmitCommandProblem.RevisionMismatch.Of(retrieved.Revision))
            .ToTask()

        // Submit it; small reports are approved right away.
        let now = clock.GetUtcNow()
        from _3 in report.Submit(submittedAt: now, autoApprovalLimit: AutoApprovalLimit)
            .MapErr(SubmitCommandProblem.NotAllowed.λ)
            .ToTask()

        // Save. Someone saving in between is also a revision mismatch.
        from saved in repository.SaveAsync(report, command.ExpectedRevision, ct)
            .MapErrT(_ => SubmitCommandProblem.RevisionMismatch.Of(retrieved.Revision))
        let _4 = ExpenseReportMetrics.RecordSubmitted(report)
        select saved;
}

/// <summary>
///     Same as <see cref="FxKitLinqHandler" />, but the sync steps bind directly instead of
///     being lifted with <c>ToTask()</c>.
/// </summary>
public sealed class FxKitLinqNoToTaskHandler(
    FxKitRepository repository,
    Policies policies,
    TimeProvider clock)
{
    private const decimal AutoApprovalLimit = 500m;

    public Task<Result<Saved, SubmitCommandProblem>> HandleAsync(
        SubmitCommand command,
        CancellationToken ct = default) =>
        // Retrieve the report.
        from retrieved in repository.GetAsync(command.Id, ct)
            .OkOrElseT(() => SubmitCommandProblem.NotFound.Of(command.Id))
        let report = retrieved.Report

        // Only the submitter can submit it.
        from _1 in policies.CanEditAsync(command.Actor, report)
            .Map(Result.RequireTrue)
            .MapErrT(_ => SubmitCommandProblem.Denied.Of())

        // The submitter must have seen the latest revision.
        from _2 in Result.RequireTrue(retrieved.Revision == command.ExpectedRevision)
            .MapErr(_ => SubmitCommandProblem.RevisionMismatch.Of(retrieved.Revision))

        // Submit it; small reports are approved right away.
        let now = clock.GetUtcNow()
        from _3 in report.Submit(submittedAt: now, autoApprovalLimit: AutoApprovalLimit)
            .MapErr(SubmitCommandProblem.NotAllowed.λ)

        // Save. Someone saving in between is also a revision mismatch.
        from saved in repository.SaveAsync(report, command.ExpectedRevision, ct)
            .MapErrT(_ => SubmitCommandProblem.RevisionMismatch.Of(retrieved.Revision))
        let _4 = ExpenseReportMetrics.RecordSubmitted(report)
        select saved;
}

/// <summary>
///     Same FxKit types, but written with <c>await</c>, <c>TryGet</c> and early returns.
/// </summary>
public sealed class FxKitImperativeHandler(
    FxKitRepository repository,
    Policies policies,
    TimeProvider clock)
{
    private const decimal AutoApprovalLimit = 500m;

    public async Task<Result<Saved, SubmitCommandProblem>> HandleAsync(
        SubmitCommand command,
        CancellationToken ct = default)
    {
        // Retrieve the report.
        var maybeRetrieved = await repository.GetAsync(command.Id, ct);
        if (!maybeRetrieved.TryGet(out var retrieved))
        {
            return SubmitCommandProblem.NotFound.Of(command.Id);
        }

        var report = retrieved.Report;

        // Only the submitter can submit it.
        if (!await policies.CanEditAsync(command.Actor, report))
        {
            return SubmitCommandProblem.Denied.Of();
        }

        // The submitter must have seen the latest revision.
        if (retrieved.Revision != command.ExpectedRevision)
        {
            return SubmitCommandProblem.RevisionMismatch.Of(retrieved.Revision);
        }

        // Submit it; small reports are approved right away.
        var now = clock.GetUtcNow();
        if (!report.Submit(now, AutoApprovalLimit).TryGet(out _, out var submitProblem))
        {
            return SubmitCommandProblem.NotAllowed.Of(submitProblem);
        }

        // Save. Someone saving in between is also a revision mismatch.
        var saveResult = await repository.SaveAsync(report, command.ExpectedRevision, ct);
        if (!saveResult.TryGet(out var saved, out _))
        {
            return SubmitCommandProblem.RevisionMismatch.Of(retrieved.Revision);
        }

        ExpenseReportMetrics.RecordSubmitted(report);
        return saved;
    }
}

/// <summary>
///     No FxKit at all: nullable returns and a hand-written problem hierarchy.
/// </summary>
public sealed class PlainHandler(
    PlainRepository repository,
    Policies policies,
    TimeProvider clock)
{
    private const decimal AutoApprovalLimit = 500m;

    public async Task<PlainOutcome> HandleAsync(
        SubmitCommand command,
        CancellationToken ct = default)
    {
        // Retrieve the report.
        var retrieved = await repository.GetAsync(command.Id, ct);
        if (retrieved is null)
        {
            return new PlainOutcome(Saved: null, Problem: new PlainSubmitProblem.NotFound(command.Id));
        }

        var report = retrieved.Report;

        // Only the submitter can submit it.
        if (!await policies.CanEditAsync(command.Actor, report))
        {
            return new PlainOutcome(Saved: null, Problem: new PlainSubmitProblem.Denied());
        }

        // The submitter must have seen the latest revision.
        if (retrieved.Revision != command.ExpectedRevision)
        {
            return new PlainOutcome(
                Saved: null,
                Problem: new PlainSubmitProblem.RevisionMismatch(retrieved.Revision));
        }

        // Submit it; small reports are approved right away.
        var now = clock.GetUtcNow();
        if (report.TrySubmit(now, AutoApprovalLimit) is { } submitProblem)
        {
            return new PlainOutcome(
                Saved: null,
                Problem: new PlainSubmitProblem.NotAllowed(submitProblem));
        }

        // Save. Someone saving in between is also a revision mismatch.
        var saved = await repository.SaveAsync(report, command.ExpectedRevision, ct);
        if (saved is null)
        {
            return new PlainOutcome(
                Saved: null,
                Problem: new PlainSubmitProblem.RevisionMismatch(retrieved.Revision));
        }

        ExpenseReportMetrics.RecordSubmitted(report);
        return new PlainOutcome(Saved: saved, Problem: null);
    }
}
