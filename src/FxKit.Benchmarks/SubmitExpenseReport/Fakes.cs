namespace FxKit.Benchmarks.SubmitExpenseReport;

public enum Scenario
{
    /// <summary>
    ///     Every step passes.
    /// </summary>
    Success,

    /// <summary>
    ///     The first step fails, so the rest is skipped.
    /// </summary>
    NotFound,

    /// <summary>
    ///     The last step fails, so every step runs.
    /// </summary>
    SaveConflict
}

/// <summary>
///     Decides how the fakes behave. When <see cref="Yield" /> is set, every fake call
///     awaits <see cref="Task.Yield" /> first, so the async state machines really suspend,
///     like they do with real I/O. Otherwise every task completes synchronously, which shows
///     the overhead of the code around the calls.
/// </summary>
public sealed record FakeSetup(Scenario Scenario, bool Yield)
{
    public static readonly Revision CurrentRevision = new(7);

    public bool Exists => Scenario != Scenario.NotFound;

    public bool Conflicts => Scenario == Scenario.SaveConflict;

    public Retrieved NewRetrieved(ExpenseReportId id) =>
        new(new ExpenseReport(id, total: 120m, lineItemCount: 3), CurrentRevision);
}

public sealed class FxKitRepository(FakeSetup setup)
{
    public async Task<Option<Retrieved>> GetAsync(ExpenseReportId id, CancellationToken ct)
    {
        if (setup.Yield)
        {
            await Task.Yield();
        }

        return setup.Exists ? Some(setup.NewRetrieved(id)) : None;
    }

    public async Task<Result<Saved, SaveConflict>> SaveAsync(
        ExpenseReport report,
        Revision expectedRevision,
        CancellationToken ct)
    {
        if (setup.Yield)
        {
            await Task.Yield();
        }

        return setup.Conflicts
            ? new SaveConflict(new Revision(expectedRevision.Value + 1))
            : new Saved(new Revision(expectedRevision.Value + 1));
    }
}

public sealed class PlainRepository(FakeSetup setup)
{
    public async Task<Retrieved?> GetAsync(ExpenseReportId id, CancellationToken ct)
    {
        if (setup.Yield)
        {
            await Task.Yield();
        }

        return setup.Exists ? setup.NewRetrieved(id) : null;
    }

    /// <summary>
    ///     Returns <c>null</c> when someone else saved in between.
    /// </summary>
    public async Task<Saved?> SaveAsync(
        ExpenseReport report,
        Revision expectedRevision,
        CancellationToken ct)
    {
        if (setup.Yield)
        {
            await Task.Yield();
        }

        return setup.Conflicts ? null : new Saved(new Revision(expectedRevision.Value + 1));
    }
}

public sealed class Policies(FakeSetup setup)
{
    public async Task<bool> CanEditAsync(Actor actor, ExpenseReport report)
    {
        if (setup.Yield)
        {
            await Task.Yield();
        }

        return true;
    }
}
