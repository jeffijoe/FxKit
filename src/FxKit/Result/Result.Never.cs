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
    public static TOk IntoOk<TOk>(this Result<TOk, Never> source)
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
    public static TErr IntoErr<TErr>(this Result<Never, TErr> source)
        where TErr : notnull =>
        // A default result is an Err with a null error, so we check the error too.
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        source.TryGet(out _, out var err) || err is null
            ? throw new InvalidOperationException("The result is default, so it has no Err value.")
            : err;

    /// <summary>
    ///     Creates a result in the Ok state that can't fail.
    /// </summary>
    /// <remarks>
    ///     It converts implicitly to a <see cref="Result{T,E}" /> with any error type. As a method
    ///     group, it turns a plain task into a step for a query with any error type. For example,
    ///     given <c>Task&lt;Receipt&gt; SendReceiptAsync(Report report)</c>:
    ///     <code><![CDATA[
    ///         Task<Result<Receipt, ReportError>> receipt =
    ///             from report in Validate(draft)
    ///             from sent in SendReceiptAsync(report).Map(Result.Ok)
    ///             select sent;
    ///     ]]></code>
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<T, Never> Ok<T>(T ok)
        where T : notnull =>
        Result<T, Never>.Ok(ok);

    /// <summary>
    ///     Creates a result in the Err state that can't succeed. It converts implicitly to a
    ///     <see cref="Result{T,E}" /> with any Ok type.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<Never, E> Err<E>(E error)
        where E : notnull =>
        Result<Never, E>.Err(error);
}
