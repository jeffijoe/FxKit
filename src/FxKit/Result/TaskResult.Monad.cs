// ReSharper disable InconsistentNaming

namespace FxKit;

public static partial class Result
{
    #region LINQ

    /// <summary>
    ///     LINQ Extension Method for `FlatMapAsyncT`.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="selector"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="U"></typeparam>
    /// <typeparam name="E"></typeparam>
    /// <returns></returns>
    public static async Task<Result<U, E>> SelectMany<T, U, E>(
        this Task<Result<T, E>> source,
        Func<T, Task<Result<U, E>>> selector)
        where T : notnull
        where U : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var ok, out var err)
            ? await selector(ok).ConfigureAwait(false)
            : Result<U, E>.Err(err);

    /// <summary>
    ///     LINQ Extension Method for `FlatMapAsyncT`.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="selector"></param>
    /// <param name="project"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="U"></typeparam>
    /// <typeparam name="UU"></typeparam>
    /// <typeparam name="E"></typeparam>
    /// <returns></returns>
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Task<Result<T, E>> source,
        Func<T, Task<Result<U, E>>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var srcOk, out var srcErr)
            ? (await selector(srcOk).ConfigureAwait(false)).TryGet(out var selOk, out var selErr)
                ? project(srcOk, selOk)
                : Result<UU, E>.Err(selErr)
            : Result<UU, E>.Err(srcErr);

    /// <summary>
    ///     LINQ Extension Method for `FlatMapAsyncT`.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="selector"></param>
    /// <param name="project"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="U"></typeparam>
    /// <typeparam name="UU"></typeparam>
    /// <typeparam name="E"></typeparam>
    /// <returns></returns>
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Task<Result<T, E>> source,
        Func<T, Task<Result<U, E>>> selector,
        Func<T, U, Task<UU>> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var srcOk, out var srcErr)
            ? (await selector(srcOk).ConfigureAwait(false)).TryGet(out var selOk, out var selErr)
                ? await project(srcOk, selOk).ConfigureAwait(false)
                : Result<UU, E>.Err(selErr)
            : Result<UU, E>.Err(srcErr);

    /// <summary>
    ///     LINQ Extension Method for binding a <c>Task</c> of <c>Result</c> to a synchronous <c>Result</c>.
    /// </summary>
    /// <remarks>
    ///     This lets a query mix async and sync steps without lifting the sync ones with
    ///     <c>ToTask()</c>, which saves a task per step. For example:
    ///     <code>
    ///         from report in repository.GetAsync(id)
    ///         from _ in report.Submit(now)
    ///         select report;
    ///     </code>
    /// </remarks>
    public static async Task<Result<U, E>> SelectMany<T, U, E>(
        this Task<Result<T, E>> source,
        Func<T, Result<U, E>> selector)
        where T : notnull
        where U : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var ok, out var err)
            ? selector(ok)
            : Result<U, E>.Err(err);

    /// <inheritdoc cref="SelectMany{T,U,E}(Task{Result{T,E}},Func{T,Result{U,E}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Task<Result<T, E>> source,
        Func<T, Result<U, E>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var srcOk, out var srcErr)
            ? selector(srcOk).TryGet(out var selOk, out var selErr)
                ? project(srcOk, selOk)
                : Result<UU, E>.Err(selErr)
            : Result<UU, E>.Err(srcErr);

    /// <summary>
    ///     LINQ Extension Method for binding a synchronous <c>Result</c> to a <c>Task</c> of <c>Result</c>.
    /// </summary>
    /// <remarks>
    ///     This lets a query start with a sync step and continue with an async one, without lifting
    ///     the sync step with <c>ToTask()</c>. For example, given these methods:
    ///     <code><![CDATA[
    ///         Result<Report, ReportError> Validate(ReportDraft draft);
    ///         Task<Result<Report, ReportError>> SaveAsync(Report report);
    ///     ]]></code>
    ///     A query can call <c>Validate</c> first and await <c>SaveAsync</c> after it:
    ///     <code><![CDATA[
    ///         Task<Result<Report, ReportError>> saved =
    ///             from report in Validate(draft)
    ///             from stored in SaveAsync(report)
    ///             select stored;
    ///     ]]></code>
    /// </remarks>
    public static async Task<Result<U, E>> SelectMany<T, U, E>(
        this Result<T, E> source,
        Func<T, Task<Result<U, E>>> selector)
        where T : notnull
        where U : notnull
        where E : notnull
        => source.TryGet(out var ok, out var err)
            ? await selector(ok).ConfigureAwait(false)
            : Result<U, E>.Err(err);

    /// <inheritdoc cref="SelectMany{T,U,E}(Result{T,E},Func{T,Task{Result{U,E}}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Result<T, E> source,
        Func<T, Task<Result<U, E>>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => source.TryGet(out var srcOk, out var srcErr)
            ? (await selector(srcOk).ConfigureAwait(false)).TryGet(out var selOk, out var selErr)
                ? project(srcOk, selOk)
                : Result<UU, E>.Err(selErr)
            : Result<UU, E>.Err(srcErr);

    /// <summary>
    ///     LINQ Extension Method for binding an async step that can't fail, so the query can have
    ///     any error type.
    /// </summary>
    /// <remarks>
    ///     Use <see cref="AsOkAsync{T}" /> to bind a plain task as a step.
    /// </remarks>
    public static async Task<Result<U, E>> SelectMany<T, U, E>(
        this Task<Result<T, E>> source,
        Func<T, Task<Result<U, Never>>> selector)
        where T : notnull
        where U : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var ok, out var err)
            ? (await selector(ok).ConfigureAwait(false)).IntoOk()
            : Result<U, E>.Err(err);

    /// <inheritdoc cref="SelectMany{T,U,E}(Task{Result{T,E}},Func{T,Task{Result{U,Never}}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Task<Result<T, E>> source,
        Func<T, Task<Result<U, Never>>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var ok, out var err)
            ? project(ok, (await selector(ok).ConfigureAwait(false)).IntoOk())
            : Result<UU, E>.Err(err);

    /// <summary>
    ///     LINQ Extension Method for binding a step that can't fail in a query over a <c>Task</c>
    ///     of <c>Result</c>, so the query can have any error type.
    /// </summary>
    public static async Task<Result<U, E>> SelectMany<T, U, E>(
        this Task<Result<T, E>> source,
        Func<T, Result<U, Never>> selector)
        where T : notnull
        where U : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var ok, out var err)
            ? selector(ok).IntoOk()
            : Result<U, E>.Err(err);

    /// <inheritdoc cref="SelectMany{T,U,E}(Task{Result{T,E}},Func{T,Result{U,Never}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Task<Result<T, E>> source,
        Func<T, Result<U, Never>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var ok, out var err)
            ? project(ok, selector(ok).IntoOk())
            : Result<UU, E>.Err(err);

    /// <summary>
    ///     LINQ Extension Method for binding an async step that can't fail after a synchronous
    ///     <c>Result</c>, so the query can have any error type.
    /// </summary>
    public static async Task<Result<U, E>> SelectMany<T, U, E>(
        this Result<T, E> source,
        Func<T, Task<Result<U, Never>>> selector)
        where T : notnull
        where U : notnull
        where E : notnull
        => source.TryGet(out var ok, out var err)
            ? (await selector(ok).ConfigureAwait(false)).IntoOk()
            : Result<U, E>.Err(err);

    /// <inheritdoc cref="SelectMany{T,U,E}(Result{T,E},Func{T,Task{Result{U,Never}}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Result<T, E> source,
        Func<T, Task<Result<U, Never>>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => source.TryGet(out var ok, out var err)
            ? project(ok, (await selector(ok).ConfigureAwait(false)).IntoOk())
            : Result<UU, E>.Err(err);

    /// <summary>
    ///     LINQ Extension Method for a query whose <c>select</c> returns a <c>Task</c>, after a
    ///     synchronous step.
    /// </summary>
    /// <remarks>
    ///     C# compiles the last <c>from</c> and the <c>select</c> into 1 <c>SelectMany</c> call, so
    ///     an async <c>select</c> needs an overload for each mix of a sync or async source and a
    ///     sync or async last step. For example, given these methods:
    ///     <code><![CDATA[
    ///         Task<Result<Report, ReportError>> FindAsync(ReportId id);
    ///         Result<Report, ReportError> Approve(Report report);
    ///         Task<Report> SaveAsync(Report report);
    ///     ]]></code>
    ///     A query can await <c>SaveAsync</c> in its <c>select</c>:
    ///     <code><![CDATA[
    ///         Task<Result<Report, ReportError>> saved =
    ///             from report in FindAsync(id)
    ///             from approved in Approve(report)
    ///             select SaveAsync(approved);
    ///     ]]></code>
    /// </remarks>
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Task<Result<T, E>> source,
        Func<T, Result<U, E>> selector,
        Func<T, U, Task<UU>> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var srcOk, out var srcErr)
            ? selector(srcOk).TryGet(out var selOk, out var selErr)
                ? await project(srcOk, selOk).ConfigureAwait(false)
                : Result<UU, E>.Err(selErr)
            : Result<UU, E>.Err(srcErr);

    /// <inheritdoc cref="SelectMany{T,U,UU,E}(Task{Result{T,E}},Func{T,Result{U,E}},Func{T,U,Task{UU}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Result<T, E> source,
        Func<T, Task<Result<U, E>>> selector,
        Func<T, U, Task<UU>> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => source.TryGet(out var srcOk, out var srcErr)
            ? (await selector(srcOk).ConfigureAwait(false)).TryGet(out var selOk, out var selErr)
                ? await project(srcOk, selOk).ConfigureAwait(false)
                : Result<UU, E>.Err(selErr)
            : Result<UU, E>.Err(srcErr);

    /// <inheritdoc cref="SelectMany{T,U,UU,E}(Task{Result{T,E}},Func{T,Result{U,E}},Func{T,U,Task{UU}})" />
    /// <remarks>
    ///     The query is synchronous up to the <c>select</c>, but since the <c>select</c> returns a
    ///     <c>Task</c>, the query returns a <c>Task</c> of <c>Result</c>.
    /// </remarks>
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Result<T, E> source,
        Func<T, Result<U, E>> selector,
        Func<T, U, Task<UU>> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => source.TryGet(out var srcOk, out var srcErr)
            ? selector(srcOk).TryGet(out var selOk, out var selErr)
                ? await project(srcOk, selOk).ConfigureAwait(false)
                : Result<UU, E>.Err(selErr)
            : Result<UU, E>.Err(srcErr);

    /// <summary>
    ///     LINQ Extension Method for a query whose <c>select</c> returns a <c>Task</c>, after a step
    ///     that can't fail.
    /// </summary>
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Task<Result<T, E>> source,
        Func<T, Task<Result<U, Never>>> selector,
        Func<T, U, Task<UU>> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var ok, out var err)
            ? await project(ok, (await selector(ok).ConfigureAwait(false)).IntoOk())
                .ConfigureAwait(false)
            : Result<UU, E>.Err(err);

    /// <inheritdoc cref="SelectMany{T,U,UU,E}(Task{Result{T,E}},Func{T,Task{Result{U,Never}}},Func{T,U,Task{UU}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Task<Result<T, E>> source,
        Func<T, Result<U, Never>> selector,
        Func<T, U, Task<UU>> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => (await source.ConfigureAwait(false)).TryGet(out var ok, out var err)
            ? await project(ok, selector(ok).IntoOk()).ConfigureAwait(false)
            : Result<UU, E>.Err(err);

    /// <inheritdoc cref="SelectMany{T,U,UU,E}(Task{Result{T,E}},Func{T,Task{Result{U,Never}}},Func{T,U,Task{UU}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Result<T, E> source,
        Func<T, Task<Result<U, Never>>> selector,
        Func<T, U, Task<UU>> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => source.TryGet(out var ok, out var err)
            ? await project(ok, (await selector(ok).ConfigureAwait(false)).IntoOk())
                .ConfigureAwait(false)
            : Result<UU, E>.Err(err);

    /// <inheritdoc cref="SelectMany{T,U,UU,E}(Task{Result{T,E}},Func{T,Task{Result{U,Never}}},Func{T,U,Task{UU}})" />
    public static async Task<Result<UU, E>> SelectMany<T, U, UU, E>(
        this Result<T, E> source,
        Func<T, Result<U, Never>> selector,
        Func<T, U, Task<UU>> project)
        where T : notnull
        where U : notnull
        where UU : notnull
        where E : notnull
        => source.TryGet(out var ok, out var err)
            ? await project(ok, selector(ok).IntoOk()).ConfigureAwait(false)
            : Result<UU, E>.Err(err);

    #endregion
}
