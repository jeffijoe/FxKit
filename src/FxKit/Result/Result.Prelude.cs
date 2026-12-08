using System.Diagnostics;

namespace FxKit;

/// <summary>
///     Result factories in the prelude.
/// </summary>
[DebuggerStepThrough]
public static partial class Prelude
{
    /// <summary>
    ///     Creates a <see cref="Result{T,E}" /> in the Ok state.
    /// </summary>
    /// <param name="ok"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="E"></typeparam>
    /// <returns></returns>
    public static Result<T, E> Ok<T, E>(T ok)
        where T : notnull
        where E : notnull
        => Result<T, E>.Ok(ok);

    /// <summary>
    ///     Creates a <see cref="Result{T,E}" /> in the Ok state that can't fail.
    /// </summary>
    /// <remarks>
    ///     It converts implicitly to a <see cref="Result{T,E}" /> with any error type, so you can
    ///     write <c>.Map(Ok)</c> without type arguments. For example, given
    ///     <c>Task&lt;Receipt&gt; SendReceiptAsync(Report report)</c>, a query can bind
    ///     <c>from sent in SendReceiptAsync(report).Map(Ok)</c> whatever its error type is.
    /// </remarks>
    public static Result<T, Never> Ok<T>(T ok)
        where T : notnull
        => Result<T, Never>.Ok(ok);

    /// <summary>
    ///     Creates a <see cref="Result{T,E}" /> in the Error state.
    /// </summary>
    /// <param name="error"></param>
    /// <typeparam name="E"></typeparam>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static Result<T, E> Err<T, E>(E error)
        where T : notnull
        where E : notnull => Result<T, E>.Err(error);

    /// <summary>
    ///     Creates a <see cref="Result{T,E}" /> in the Error state that can't succeed. It converts
    ///     implicitly to a <see cref="Result{T,E}" /> with any Ok type.
    /// </summary>
    public static Result<Never, E> Err<E>(E error)
        where E : notnull
        => Result<Never, E>.Err(error);
}
