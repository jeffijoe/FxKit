using System.Diagnostics;
using System.Runtime.CompilerServices;
using FxKit.CompilerServices;
using FxKit.Extensions;

namespace FxKit;

public static partial class Validation
{
    /// <summary>
    ///     Applies the given argument to the Validation's inner unary function and executes it.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Applicative behavior of the <see cref="Validation{T,E}" /> Monad is implemented in a manner
    ///         that will harvest and coalesce errors.
    ///     </para>
    ///     <para>
    ///         You can use this behavior to eagerly run multiple validators and collect the validation
    ///         failures from each into one <see cref="Validation{T,E}" /> containing either the validated
    ///         value or the various validation errors that occurred throughout the process.
    ///     </para>
    /// </remarks>
    /// <param name="source"></param>
    /// <param name="arg"></param>
    /// <typeparam name="TValid"></typeparam>
    /// <typeparam name="TNewValid"></typeparam>
    /// <typeparam name="TInvalid"></typeparam>
    /// <returns></returns>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<TNewValid, TInvalid> Apply<TValid, TNewValid, TInvalid>(
        this Validation<Func<TValid, TNewValid>, TInvalid> source,
        Validation<TValid, TInvalid> arg)
        where TValid : notnull
        where TNewValid : notnull
        where TInvalid : notnull
        => source.TryGet(out var f, out var sourceErrors)
            ? arg.TryGet(out var t, out var argErrors)
                ? Validation<TNewValid, TInvalid>.Valid(f(t))
                : Validation<TNewValid, TInvalid>.Invalid(argErrors)
            : Validation<TNewValid, TInvalid>.Invalid(CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<Func<T2, R>, TInvalid> Apply<T1, T2, R, TInvalid>(
        this Validation<Func<T1, T2, R>, TInvalid> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull
        => source.TryGet(out var f, out var sourceErrors)
            ? arg.TryGet(out var t1, out var argErrors)
                ? Validation<Func<T2, R>, TInvalid>.Valid(f.Apply(t1))
                : Validation<Func<T2, R>, TInvalid>.Invalid(argErrors)
            : Validation<Func<T2, R>, TInvalid>.Invalid(CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<Func<T2, T3, R>, TInvalid> Apply<T1, T2, T3, R, TInvalid>(
        this Validation<Func<T1, T2, T3, R>, TInvalid> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => source.TryGet(out var f, out var sourceErrors)
        ? arg.TryGet(out var t1, out var argErrors)
            ? Validation<Func<T2, T3, R>, TInvalid>.Valid(f.Apply(t1))
            : Validation<Func<T2, T3, R>, TInvalid>.Invalid(argErrors)
        : Validation<Func<T2, T3, R>, TInvalid>.Invalid(CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, T4, R>, TInvalid> Apply<T1, T2, T3, T4, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, R>, TInvalid> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => source.TryGet(out var f, out var sourceErrors)
        ? arg.TryGet(out var t1, out var argErrors)
            ? Validation<Func<T2, T3, T4, R>, TInvalid>.Valid(f.Apply(t1))
            : Validation<Func<T2, T3, T4, R>, TInvalid>.Invalid(argErrors)
        : Validation<Func<T2, T3, T4, R>, TInvalid>.Invalid(CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<Func<T2, T3, T4, T5, R>, TInvalid> Apply<T1, T2, T3, T4, T5, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, R>, TInvalid> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => source.TryGet(out var f, out var sourceErrors)
        ? arg.TryGet(out var t1, out var argErrors)
            ? Validation<Func<T2, T3, T4, T5, R>, TInvalid>.Valid(f.Apply(t1))
            : Validation<Func<T2, T3, T4, T5, R>, TInvalid>.Invalid(argErrors)
        : Validation<Func<T2, T3, T4, T5, R>, TInvalid>.Invalid(CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<Func<T2, T3, T4, T5, T6, R>, TInvalid> Apply<T1, T2, T3, T4, T5, T6, R,
        TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, R>, TInvalid> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => source.TryGet(out var f, out var sourceErrors)
        ? arg.TryGet(out var t1, out var argErrors)
            ? Validation<Func<T2, T3, T4, T5, T6, R>, TInvalid>.Valid(f.Apply(t1))
            : Validation<Func<T2, T3, T4, T5, T6, R>, TInvalid>.Invalid(argErrors)
        : Validation<Func<T2, T3, T4, T5, T6, R>, TInvalid>.Invalid(CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<Func<T2, T3, T4, T5, T6, T7, R>, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7,
        R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, R>, TInvalid> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => source.TryGet(out var f, out var sourceErrors)
        ? arg.TryGet(out var t1, out var argErrors)
            ? Validation<Func<T2, T3, T4, T5, T6, T7, R>, TInvalid>.Valid(f.Apply(t1))
            : Validation<Func<T2, T3, T4, T5, T6, T7, R>, TInvalid>.Invalid(argErrors)
        : Validation<Func<T2, T3, T4, T5, T6, T7, R>, TInvalid>.Invalid(
            CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<Func<T2, T3, T4, T5, T6, T7, T8, R>, TInvalid>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, R, TInvalid>(
            this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, R>, TInvalid> source,
            Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => source.TryGet(out var f, out var sourceErrors)
        ? arg.TryGet(out var t1, out var argErrors)
            ? Validation<Func<T2, T3, T4, T5, T6, T7, T8, R>, TInvalid>.Valid(f.Apply(t1))
            : Validation<Func<T2, T3, T4, T5, T6, T7, T8, R>, TInvalid>.Invalid(argErrors)
        : Validation<Func<T2, T3, T4, T5, T6, T7, T8, R>, TInvalid>.Invalid(
            CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, R>, TInvalid>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, R, TInvalid>(
            this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, R>, TInvalid> source,
            Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => source.TryGet(out var f, out var sourceErrors)
        ? arg.TryGet(out var t1, out var argErrors)
            ? Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, R>, TInvalid>.Valid(f.Apply(t1))
            : Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, R>, TInvalid>.Invalid(argErrors)
        : Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, R>, TInvalid>.Invalid(
            CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, T10, R>, TInvalid>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R, TInvalid>(
            this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R>, TInvalid> source,
            Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => source.TryGet(out var f, out var sourceErrors)
        ? arg.TryGet(out var t1, out var argErrors)
            ? Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, T10, R>, TInvalid>.Valid(f.Apply(t1))
            : Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, T10, R>, TInvalid>.Invalid(argErrors)
        : Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, T10, R>, TInvalid>.Invalid(
            CombineErrors(sourceErrors, arg));

    /// <summary>
    ///     Combines the source's errors with the argument's errors, if it has any.
    /// </summary>
    private static ErrorList<TInvalid> CombineErrors<TArg, TInvalid>(
        ErrorList<TInvalid> sourceErrors,
        Validation<TArg, TInvalid> arg)
        where TArg : notnull
        where TInvalid : notnull =>
        ErrorList<TInvalid>.Collect(sourceErrors, arg.Errors);

    #region Multiple-Argument Apply

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, R, TInvalid>(
        this Validation<Func<T1, T2, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2)
        where T1 : notnull
        where T2 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        // We only check `IsValid` here, so the valid path never reads the errors. We use `&`
        // since every check is just a field read.
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(arg1.ValueOrDefault, arg2.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, R, TInvalid>(
        this Valid<Func<T1, T2, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2)
        where T1 : notnull
        where T2 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value).Apply(arg1, arg2);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, R, TInvalid>(
        this Validation<Func<T1, T2, T3, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, R, TInvalid>(
        this Valid<Func<T1, T2, T3, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value).Apply(arg1, arg2, arg3);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value).Apply(arg1, arg2, arg3, arg4);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value).Apply(arg1, arg2, arg3, arg4, arg5);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value).Apply(arg1, arg2, arg3, arg4, arg5, arg6);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value).Apply(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value).Apply(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid &
            arg9.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault,
                    arg9.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors,
                arg9.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value)
            .Apply(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid &
            arg9.IsValid &
            arg10.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault,
                    arg9.ValueOrDefault,
                    arg10.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors,
                arg9.Errors,
                arg10.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value)
            .Apply(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, R,
        TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid &
            arg9.IsValid &
            arg10.IsValid &
            arg11.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault,
                    arg9.ValueOrDefault,
                    arg10.ValueOrDefault,
                    arg11.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors,
                arg9.Errors,
                arg10.Errors,
                arg11.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, R,
        TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value)
            .Apply(
                arg1,
                arg2,
                arg3,
                arg4,
                arg5,
                arg6,
                arg7,
                arg8,
                arg9,
                arg10,
                arg11);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, R,
        TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, R>, TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid &
            arg9.IsValid &
            arg10.IsValid &
            arg11.IsValid &
            arg12.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault,
                    arg9.ValueOrDefault,
                    arg10.ValueOrDefault,
                    arg11.ValueOrDefault,
                    arg12.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors,
                arg9.Errors,
                arg10.Errors,
                arg11.Errors,
                arg12.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, R,
        TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value)
            .Apply(
                arg1,
                arg2,
                arg3,
                arg4,
                arg5,
                arg6,
                arg7,
                arg8,
                arg9,
                arg10,
                arg11,
                arg12);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, R>, TInvalid>
            source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12,
        Validation<T13, TInvalid> arg13)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where T13 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid &
            arg9.IsValid &
            arg10.IsValid &
            arg11.IsValid &
            arg12.IsValid &
            arg13.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault,
                    arg9.ValueOrDefault,
                    arg10.ValueOrDefault,
                    arg11.ValueOrDefault,
                    arg12.ValueOrDefault,
                    arg13.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors,
                arg9.Errors,
                arg10.Errors,
                arg11.Errors,
                arg12.Errors,
                arg13.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12,
        Validation<T13, TInvalid> arg13)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where T13 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value)
            .Apply(
                arg1,
                arg2,
                arg3,
                arg4,
                arg5,
                arg6,
                arg7,
                arg8,
                arg9,
                arg10,
                arg11,
                arg12,
                arg13);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        T14, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, R>, TInvalid>
            source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12,
        Validation<T13, TInvalid> arg13,
        Validation<T14, TInvalid> arg14)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where T13 : notnull
        where T14 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid &
            arg9.IsValid &
            arg10.IsValid &
            arg11.IsValid &
            arg12.IsValid &
            arg13.IsValid &
            arg14.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault,
                    arg9.ValueOrDefault,
                    arg10.ValueOrDefault,
                    arg11.ValueOrDefault,
                    arg12.ValueOrDefault,
                    arg13.ValueOrDefault,
                    arg14.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors,
                arg9.Errors,
                arg10.Errors,
                arg11.Errors,
                arg12.Errors,
                arg13.Errors,
                arg14.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        T14, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12,
        Validation<T13, TInvalid> arg13,
        Validation<T14, TInvalid> arg14)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where T13 : notnull
        where T14 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value)
            .Apply(
                arg1,
                arg2,
                arg3,
                arg4,
                arg5,
                arg6,
                arg7,
                arg8,
                arg9,
                arg10,
                arg11,
                arg12,
                arg13,
                arg14);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        T14, T15, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, R>,
            TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12,
        Validation<T13, TInvalid> arg13,
        Validation<T14, TInvalid> arg14,
        Validation<T15, TInvalid> arg15)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where T13 : notnull
        where T14 : notnull
        where T15 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid &
            arg9.IsValid &
            arg10.IsValid &
            arg11.IsValid &
            arg12.IsValid &
            arg13.IsValid &
            arg14.IsValid &
            arg15.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault,
                    arg9.ValueOrDefault,
                    arg10.ValueOrDefault,
                    arg11.ValueOrDefault,
                    arg12.ValueOrDefault,
                    arg13.ValueOrDefault,
                    arg14.ValueOrDefault,
                    arg15.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors,
                arg9.Errors,
                arg10.Errors,
                arg11.Errors,
                arg12.Errors,
                arg13.Errors,
                arg14.Errors,
                arg15.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        T14, T15, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, R>> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12,
        Validation<T13, TInvalid> arg13,
        Validation<T14, TInvalid> arg14,
        Validation<T15, TInvalid> arg15)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where T13 : notnull
        where T14 : notnull
        where T15 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value)
            .Apply(
                arg1,
                arg2,
                arg3,
                arg4,
                arg5,
                arg6,
                arg7,
                arg8,
                arg9,
                arg10,
                arg11,
                arg12,
                arg13,
                arg14,
                arg15);

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        T14, T15, T16, R, TInvalid>(
        this Validation<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, R>,
            TInvalid> source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12,
        Validation<T13, TInvalid> arg13,
        Validation<T14, TInvalid> arg14,
        Validation<T15, TInvalid> arg15,
        Validation<T16, TInvalid> arg16)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where T13 : notnull
        where T14 : notnull
        where T15 : notnull
        where T16 : notnull
        where R : notnull
        where TInvalid : notnull
    {
        if (source.IsValid &
            arg1.IsValid &
            arg2.IsValid &
            arg3.IsValid &
            arg4.IsValid &
            arg5.IsValid &
            arg6.IsValid &
            arg7.IsValid &
            arg8.IsValid &
            arg9.IsValid &
            arg10.IsValid &
            arg11.IsValid &
            arg12.IsValid &
            arg13.IsValid &
            arg14.IsValid &
            arg15.IsValid &
            arg16.IsValid)
        {
            return Validation<R, TInvalid>.Valid(
                source.ValueOrDefault(
                    arg1.ValueOrDefault,
                    arg2.ValueOrDefault,
                    arg3.ValueOrDefault,
                    arg4.ValueOrDefault,
                    arg5.ValueOrDefault,
                    arg6.ValueOrDefault,
                    arg7.ValueOrDefault,
                    arg8.ValueOrDefault,
                    arg9.ValueOrDefault,
                    arg10.ValueOrDefault,
                    arg11.ValueOrDefault,
                    arg12.ValueOrDefault,
                    arg13.ValueOrDefault,
                    arg14.ValueOrDefault,
                    arg15.ValueOrDefault,
                    arg16.ValueOrDefault));
        }

        return Validation<R, TInvalid>.Invalid(
            ErrorList<TInvalid>.Collect(
                source.Errors,
                arg1.Errors,
                arg2.Errors,
                arg3.Errors,
                arg4.Errors,
                arg5.Errors,
                arg6.Errors,
                arg7.Errors,
                arg8.Errors,
                arg9.Errors,
                arg10.Errors,
                arg11.Errors,
                arg12.Errors,
                arg13.Errors,
                arg14.Errors,
                arg15.Errors,
                arg16.Errors));
    }

    /// <summary>
    ///     Applies all the arguments to the inner function at once, and collects the errors of
    ///     every invalid one. It gives the same result as calling <c>Apply</c> once per argument,
    ///     but it doesn't allocate a partially applied function for each argument.
    /// </summary>
    [DebuggerHidden]
    public static Validation<R, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        T14, T15, T16, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, R>>
            source,
        Validation<T1, TInvalid> arg1,
        Validation<T2, TInvalid> arg2,
        Validation<T3, TInvalid> arg3,
        Validation<T4, TInvalid> arg4,
        Validation<T5, TInvalid> arg5,
        Validation<T6, TInvalid> arg6,
        Validation<T7, TInvalid> arg7,
        Validation<T8, TInvalid> arg8,
        Validation<T9, TInvalid> arg9,
        Validation<T10, TInvalid> arg10,
        Validation<T11, TInvalid> arg11,
        Validation<T12, TInvalid> arg12,
        Validation<T13, TInvalid> arg13,
        Validation<T14, TInvalid> arg14,
        Validation<T15, TInvalid> arg15,
        Validation<T16, TInvalid> arg16)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull
        where T11 : notnull
        where T12 : notnull
        where T13 : notnull
        where T14 : notnull
        where T15 : notnull
        where T16 : notnull
        where R : notnull
        where TInvalid : notnull =>
        BakeErr<TInvalid>.Valid(source.Value)
            .Apply(
                arg1,
                arg2,
                arg3,
                arg4,
                arg5,
                arg6,
                arg7,
                arg8,
                arg9,
                arg10,
                arg11,
                arg12,
                arg13,
                arg14,
                arg15,
                arg16);

    #endregion

    // Summary: You don't need to worry about these. They were added to solve specific type inference
    // edge cases and everything should just work.
    //
    // These `Apply` methods are accessible on the `Validation.Valid<T>` variant and are used for type
    // inference purposes.
    //
    // For each arity, there are two overloads - one that works on `Validation<T, E>` in cases
    // where the error type is known, and one that works in terms of `Validation.Valid<T>`, which
    // assumes you are passing a valid argument into a valid function.
    //
    // The former type act in the same way as `BakeErr`, and prevent needing to specify the error type.
    // These methods construct a `Validation<T, E>` instance and delegate to the instance's
    // `Apply` implementation.
    //
    // The latter type are used when you want to pass a valid value as the first argument for a factory
    // without going through a validation function. This is a special case of the above.

    #region Valid-Side Apply Helper

    /// <summary>
    ///     Applies the given argument to the Validation's inner unary function and executes it.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Applicative behavior of the <see cref="Validation{T,E}" /> Monad is implemented in a manner
    ///         that will harvest and coalesce errors.
    ///     </para>
    ///     <para>
    ///         You can use this behavior to eagerly run multiple validators and collect the validation
    ///         failures from each into one <see cref="Validation{T,E}" /> containing either the validated
    ///         value or the various validation errors that occurred throughout the process.
    ///     </para>
    /// </remarks>
    /// <param name="source"></param>
    /// <param name="arg"></param>
    /// <typeparam name="TValid"></typeparam>
    /// <typeparam name="TNewValid"></typeparam>
    /// <typeparam name="TInvalid"></typeparam>
    /// <returns></returns>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<TNewValid, TInvalid> Apply<TValid, TNewValid, TInvalid>(
        this Valid<Func<TValid, TNewValid>> source,
        Validation<TValid, TInvalid> arg)
        where TValid : notnull
        where TNewValid : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Applies the argument to the given function.
    /// </summary>
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<R> Apply<T, R>(
        this Valid<Func<T, R>> source,
        Valid<T> arg)
        where T : notnull
        where R : notnull
        => new(source.Value(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, R>, TInvalid> Apply<T1, T2, R, TInvalid>(
        this Valid<Func<T1, T2, R>> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, R>> Apply<T1, T2, R>(
        this Valid<Func<T1, T2, R>> source,
        Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, R>, TInvalid> Apply<T1, T2, T3, R, TInvalid>(
        this Valid<Func<T1, T2, T3, R>> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, T3, R>> Apply<T1, T2, T3, R>(
        this Valid<Func<T1, T2, T3, R>> source,
        Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, T4, R>, TInvalid> Apply<T1, T2, T3, T4, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, R>> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, T3, T4, R>> Apply<T1, T2, T3, T4, R>(
        this Valid<Func<T1, T2, T3, T4, R>> source,
        Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, T4, T5, R>, TInvalid> Apply<T1, T2, T3, T4, T5, R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, R>> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, T3, T4, T5, R>> Apply<T1, T2, T3, T4, T5, R>(
        this Valid<Func<T1, T2, T3, T4, T5, R>> source,
        Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, T4, T5, T6, R>, TInvalid> Apply<T1, T2, T3, T4, T5, T6, R,
        TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, R>> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, T3, T4, T5, T6, R>> Apply<T1, T2, T3, T4, T5, T6, R>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, R>> source,
        Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, T4, T5, T6, T7, R>, TInvalid> Apply<T1, T2, T3, T4, T5, T6, T7,
        R, TInvalid>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, R>> source,
        Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, T3, T4, T5, T6, T7, R>> Apply<T1, T2, T3, T4, T5, T6, T7, R>(
        this Valid<Func<T1, T2, T3, T4, T5, T6, T7, R>> source,
        Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, T4, T5, T6, T7, T8, R>, TInvalid>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, R, TInvalid>(
            this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, R>> source,
            Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, T3, T4, T5, T6, T7, T8, R>>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, R>(
            this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, R>> source,
            Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, R>, TInvalid>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, R, TInvalid>(
            this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, R>> source,
            Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// ///
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, T3, T4, T5, T6, T7, T8, T9, R>>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, R>(
            this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, R>> source,
            Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Validation<Func<T2, T3, T4, T5, T6, T7, T8, T9, T10, R>, TInvalid>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R, TInvalid>(
            this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R>> source,
            Validation<T1, TInvalid> arg)
        where T1 : notnull
        where TInvalid : notnull => BakeErr<TInvalid>.Valid(source.Value).Apply(arg);

    /// <summary>
    ///     Partially applies the given argument to the inner function.
    /// </summary>
    /// ///
    /// <remarks>
    ///     Can aid type inference in some instances when passing a default valid value.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Valid<Func<T2, T3, T4, T5, T6, T7, T8, T9, T10, R>>
        Apply<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R>(
            this Valid<Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, R>> source,
            Valid<T1> arg)
        where T1 : notnull
        => new(source.Value.Apply(arg.Value));

    #endregion
}
