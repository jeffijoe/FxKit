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
    private static IEnumerable<TInvalid> CombineErrors<TArg, TInvalid>(
        IEnumerable<TInvalid> sourceErrors,
        Validation<TArg, TInvalid> arg)
        where TArg : notnull
        where TInvalid : notnull =>
        arg.TryGet(out _, out var argErrors)
            ? sourceErrors
            : sourceErrors.Concat(argErrors);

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
        // We use `&` instead of `&&`, so we get the errors of every validation. The compiler
        // can't follow `NotNullWhen` through `&`, which is why the values need a `!`.
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!));
        }

        return Validation<R, TInvalid>.Invalid(CollectErrors(errors0, errors1, errors2));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!, t3!));
        }

        return Validation<R, TInvalid>.Invalid(CollectErrors(errors0, errors1, errors2, errors3));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!, t3!, t4!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(errors0, errors1, errors2, errors3, errors4));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!, t3!, t4!, t5!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(errors0, errors1, errors2, errors3, errors4, errors5));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!, t3!, t4!, t5!, t6!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(errors0, errors1, errors2, errors3, errors4, errors5, errors6));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!, t3!, t4!, t5!, t6!, t7!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(errors0, errors1, errors2, errors3, errors4, errors5, errors6, errors7));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!, t3!, t4!, t5!, t6!, t7!, t8!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8) &
            arg9.TryGet(out var t9, out var errors9))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!, t3!, t4!, t5!, t6!, t7!, t8!, t9!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8,
                errors9));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8) &
            arg9.TryGet(out var t9, out var errors9) &
            arg10.TryGet(out var t10, out var errors10))
        {
            return Validation<R, TInvalid>.Valid(f!(t1!, t2!, t3!, t4!, t5!, t6!, t7!, t8!, t9!, t10!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8,
                errors9,
                errors10));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8) &
            arg9.TryGet(out var t9, out var errors9) &
            arg10.TryGet(out var t10, out var errors10) &
            arg11.TryGet(out var t11, out var errors11))
        {
            return Validation<R, TInvalid>.Valid(
                f!(
                    t1!,
                    t2!,
                    t3!,
                    t4!,
                    t5!,
                    t6!,
                    t7!,
                    t8!,
                    t9!,
                    t10!,
                    t11!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8,
                errors9,
                errors10,
                errors11));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8) &
            arg9.TryGet(out var t9, out var errors9) &
            arg10.TryGet(out var t10, out var errors10) &
            arg11.TryGet(out var t11, out var errors11) &
            arg12.TryGet(out var t12, out var errors12))
        {
            return Validation<R, TInvalid>.Valid(
                f!(
                    t1!,
                    t2!,
                    t3!,
                    t4!,
                    t5!,
                    t6!,
                    t7!,
                    t8!,
                    t9!,
                    t10!,
                    t11!,
                    t12!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8,
                errors9,
                errors10,
                errors11,
                errors12));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8) &
            arg9.TryGet(out var t9, out var errors9) &
            arg10.TryGet(out var t10, out var errors10) &
            arg11.TryGet(out var t11, out var errors11) &
            arg12.TryGet(out var t12, out var errors12) &
            arg13.TryGet(out var t13, out var errors13))
        {
            return Validation<R, TInvalid>.Valid(
                f!(
                    t1!,
                    t2!,
                    t3!,
                    t4!,
                    t5!,
                    t6!,
                    t7!,
                    t8!,
                    t9!,
                    t10!,
                    t11!,
                    t12!,
                    t13!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8,
                errors9,
                errors10,
                errors11,
                errors12,
                errors13));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8) &
            arg9.TryGet(out var t9, out var errors9) &
            arg10.TryGet(out var t10, out var errors10) &
            arg11.TryGet(out var t11, out var errors11) &
            arg12.TryGet(out var t12, out var errors12) &
            arg13.TryGet(out var t13, out var errors13) &
            arg14.TryGet(out var t14, out var errors14))
        {
            return Validation<R, TInvalid>.Valid(
                f!(
                    t1!,
                    t2!,
                    t3!,
                    t4!,
                    t5!,
                    t6!,
                    t7!,
                    t8!,
                    t9!,
                    t10!,
                    t11!,
                    t12!,
                    t13!,
                    t14!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8,
                errors9,
                errors10,
                errors11,
                errors12,
                errors13,
                errors14));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8) &
            arg9.TryGet(out var t9, out var errors9) &
            arg10.TryGet(out var t10, out var errors10) &
            arg11.TryGet(out var t11, out var errors11) &
            arg12.TryGet(out var t12, out var errors12) &
            arg13.TryGet(out var t13, out var errors13) &
            arg14.TryGet(out var t14, out var errors14) &
            arg15.TryGet(out var t15, out var errors15))
        {
            return Validation<R, TInvalid>.Valid(
                f!(
                    t1!,
                    t2!,
                    t3!,
                    t4!,
                    t5!,
                    t6!,
                    t7!,
                    t8!,
                    t9!,
                    t10!,
                    t11!,
                    t12!,
                    t13!,
                    t14!,
                    t15!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8,
                errors9,
                errors10,
                errors11,
                errors12,
                errors13,
                errors14,
                errors15));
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
        if (source.TryGet(out var f, out var errors0) &
            arg1.TryGet(out var t1, out var errors1) &
            arg2.TryGet(out var t2, out var errors2) &
            arg3.TryGet(out var t3, out var errors3) &
            arg4.TryGet(out var t4, out var errors4) &
            arg5.TryGet(out var t5, out var errors5) &
            arg6.TryGet(out var t6, out var errors6) &
            arg7.TryGet(out var t7, out var errors7) &
            arg8.TryGet(out var t8, out var errors8) &
            arg9.TryGet(out var t9, out var errors9) &
            arg10.TryGet(out var t10, out var errors10) &
            arg11.TryGet(out var t11, out var errors11) &
            arg12.TryGet(out var t12, out var errors12) &
            arg13.TryGet(out var t13, out var errors13) &
            arg14.TryGet(out var t14, out var errors14) &
            arg15.TryGet(out var t15, out var errors15) &
            arg16.TryGet(out var t16, out var errors16))
        {
            return Validation<R, TInvalid>.Valid(
                f!(
                    t1!,
                    t2!,
                    t3!,
                    t4!,
                    t5!,
                    t6!,
                    t7!,
                    t8!,
                    t9!,
                    t10!,
                    t11!,
                    t12!,
                    t13!,
                    t14!,
                    t15!,
                    t16!));
        }

        return Validation<R, TInvalid>.Invalid(
            CollectErrors(
                errors0,
                errors1,
                errors2,
                errors3,
                errors4,
                errors5,
                errors6,
                errors7,
                errors8,
                errors9,
                errors10,
                errors11,
                errors12,
                errors13,
                errors14,
                errors15,
                errors16));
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

    /// <summary>
    ///     Collects the errors of every invalid validation, in order.
    /// </summary>
    private static List<TInvalid> CollectErrors<TInvalid>(
        params ReadOnlySpan<IEnumerable<TInvalid>?> errors)
    {
        var result = new List<TInvalid>();
        foreach (var error in errors)
        {
            if (error is not null)
            {
                result.AddRange(error);
            }
        }

        return result;
    }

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
