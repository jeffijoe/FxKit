using System.Diagnostics;
using System.Runtime.CompilerServices;
using FxKit.CompilerServices;

namespace FxKit;

public static partial class Result
{
    /// <summary>
    ///     Returns the Ok value of a result that can't fail.
    /// </summary>
    /// <exception cref="InvalidOperationException">The result is <c>default</c>.</exception>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static TOk IntoOk<TOk>(this Result<TOk, Infallible> source)
        where TOk : notnull =>
        source.TryGet(out var ok, out _)
            ? ok
            : throw new InvalidOperationException("The result is default, so it has no Ok value.");

    /// <summary>
    ///     Returns the Err value of a result that can't succeed.
    /// </summary>
    /// <exception cref="InvalidOperationException">The result is <c>default</c>.</exception>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static TErr IntoErr<TErr>(this Result<Infallible, TErr> source)
        where TErr : notnull =>
        // A default result is an Err with a null error, so we check the error too.
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        source.TryGet(out _, out var err) || err is null
            ? throw new InvalidOperationException("The result is default, so it has no Err value.")
            : err;

    /// <summary>
    ///     Turns a task into a task of a result that can't fail.
    /// </summary>
    /// <remarks>
    ///     This lets a LINQ query over results bind a step that returns a plain task. For example,
    ///     given this method:
    ///     <code><![CDATA[
    ///         Task<Receipt> SendReceiptAsync(Report report);
    ///     ]]></code>
    ///     A query with any error type can bind it as a step:
    ///     <code><![CDATA[
    ///         Task<Result<Receipt, ReportError>> receipt =
    ///             from report in Validate(draft)
    ///             from sent in SendReceiptAsync(report)
    ///                 .AsOkAsync()
    ///             select sent;
    ///     ]]></code>
    /// </remarks>
    public static async Task<Result<T, Infallible>> AsOkAsync<T>(this Task<T> source)
        where T : notnull =>
        Result<T, Infallible>.Ok(await source.ConfigureAwait(false));
}
