namespace FxKit;

/// <summary>
///     Cached completed tasks for <see cref="Option{T}" />.
/// </summary>
internal static class OptionCompletedTasks<T>
    where T : notnull
{
    /// <summary>
    ///     A completed task with <c>None</c>. Since it doesn't contain a value, every caller can
    ///     share it instead of allocating a new task with <see cref="Task.FromResult{TResult}" />.
    /// </summary>
    public static readonly Task<Option<T>> None = Task.FromResult(Option<T>.None);
}
