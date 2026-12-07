using System.Diagnostics;
using System.Runtime.CompilerServices;

// ReSharper disable InconsistentNaming

namespace FxKit;

public static partial class Option
{
    #region LINQ

    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Option<U>> SelectMany<T, U>(
        this Task<Option<T>> source,
        Func<T, Task<Option<U>>> selector)
        where T : notnull
        where U : notnull =>
        (await source.ConfigureAwait(false)).TryGet(out var srcValue)
            ? await selector(srcValue).ConfigureAwait(false)
            : Option<U>.None;

    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Option<UU>> SelectMany<T, U, UU>(
        this Task<Option<T>> source,
        Func<T, Task<Option<U>>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull =>
        (await source.ConfigureAwait(false)).TryGet(out var srcValue) &&
        (await selector(srcValue).ConfigureAwait(false)).TryGet(out var selValue)
            ? Option<UU>.Some(project(srcValue, selValue))
            : Option<UU>.None;

    /// <summary>
    ///     LINQ Extension Method for binding a <c>Task</c> of <c>Option</c> to a synchronous <c>Option</c>.
    /// </summary>
    /// <remarks>
    ///     This lets a query mix async and sync steps without lifting the sync ones with
    ///     <c>ToTask()</c>, which saves a task per step.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Option<U>> SelectMany<T, U>(
        this Task<Option<T>> source,
        Func<T, Option<U>> selector)
        where T : notnull
        where U : notnull =>
        (await source.ConfigureAwait(false)).TryGet(out var srcValue)
            ? selector(srcValue)
            : Option<U>.None;

    /// <inheritdoc cref="SelectMany{T,U}(Task{Option{T}},Func{T,Option{U}})" />
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Option<UU>> SelectMany<T, U, UU>(
        this Task<Option<T>> source,
        Func<T, Option<U>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull =>
        (await source.ConfigureAwait(false)).TryGet(out var srcValue) &&
        selector(srcValue).TryGet(out var selValue)
            ? Option<UU>.Some(project(srcValue, selValue))
            : Option<UU>.None;

    /// <summary>
    ///     LINQ Extension Method for binding a synchronous <c>Option</c> to a <c>Task</c> of <c>Option</c>.
    /// </summary>
    /// <remarks>
    ///     This lets a query start with a sync step and continue with an async one, without lifting
    ///     the sync step with <c>ToTask()</c>. For example, given these methods:
    ///     <code><![CDATA[
    ///         Option<Report> Find(ReportId id);
    ///         Task<Option<Owner>> FindOwnerAsync(Report report);
    ///     ]]></code>
    ///     A query can call <c>Find</c> first and await <c>FindOwnerAsync</c> after it:
    ///     <code><![CDATA[
    ///         Task<Option<Owner>> owner =
    ///             from report in Find(id)
    ///             from found in FindOwnerAsync(report)
    ///             select found;
    ///     ]]></code>
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Option<U>> SelectMany<T, U>(
        this Option<T> source,
        Func<T, Task<Option<U>>> selector)
        where T : notnull
        where U : notnull =>
        source.TryGet(out var srcValue)
            ? await selector(srcValue).ConfigureAwait(false)
            : Option<U>.None;

    /// <inheritdoc cref="SelectMany{T,U}(Option{T},Func{T,Task{Option{U}}})" />
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Option<UU>> SelectMany<T, U, UU>(
        this Option<T> source,
        Func<T, Task<Option<U>>> selector,
        Func<T, U, UU> project)
        where T : notnull
        where U : notnull
        where UU : notnull =>
        source.TryGet(out var srcValue) &&
        (await selector(srcValue).ConfigureAwait(false)).TryGet(out var selValue)
            ? Option<UU>.Some(project(srcValue, selValue))
            : Option<UU>.None;

    #endregion
}
