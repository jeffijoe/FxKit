using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using FxKit.CompilerServices;

namespace FxKit;

/// <summary>
///     A structure that holds either a value in a <c>Valid</c> state or an <c>Invalid</c> state
///     with validation errors.
/// </summary>
/// <remarks>
///     Applicative behavior of this structure is implemented as harvest and coalesce failures.
/// </remarks>
/// <typeparam name="TValid"></typeparam>
/// <typeparam name="TInvalid"></typeparam>
[DebuggerDisplay("{ToString()}")]
[DebuggerStepThrough]
[Functor]
public readonly struct Validation<TValid, TInvalid>
    where TValid : notnull
    where TInvalid : notnull
{
    /// <summary>
    ///     The `Valid` value.
    /// </summary>
    private readonly TValid _value;

    /// <summary>
    ///     The errors in `Invalid`. It's empty in `Valid`, which is also how we tell the 2 apart.
    /// </summary>
    private readonly ErrorList<TInvalid> _errors;

    /// <summary>
    ///     Indicates whether this structure is in a valid state.
    /// </summary>
    public bool IsValid => _errors.Count == 0;

    /// <summary>
    ///     The `Valid` value, or <c>default</c> when it's invalid.
    /// </summary>
    internal TValid ValueOrDefault => _value;

    /// <summary>
    ///     The errors, which are empty when it's valid.
    /// </summary>
    internal ErrorList<TInvalid> Errors => _errors;

    private Validation(TValid valid, ErrorList<TInvalid> errors)
    {
        _value = valid;
        _errors = errors;
    }

    /// <summary>
    ///     Constructs a <see cref="Validation{T,E}" /> in the `Valid` state.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static Validation<TValid, TInvalid> Valid(TValid value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(
                nameof(value),
                "A Validation can't be constructed as Valid with a null value");
        }

        return new Validation<TValid, TInvalid>(valid: value, errors: default);
    }

    /// <summary>
    ///     Constructs a <see cref="Validation{T,E}" /> in the `Invalid` state with a single error.
    /// </summary>
    /// <param name="error"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static Validation<TValid, TInvalid> Invalid(TInvalid error)
    {
        if (error is null)
        {
            throw new ArgumentNullException(
                nameof(error),
                "A Validation can't be constructed as Invalid with a null error");
        }

        return new Validation<TValid, TInvalid>(valid: default!, errors: new ErrorList<TInvalid>(error));
    }

    /// <summary>
    ///     Constructs a <see cref="Validation{T,E}" /> in the `Invalid` state.
    /// </summary>
    /// <param name="errors"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static Validation<TValid, TInvalid> Invalid(params TInvalid[] errors)
    {
        if (errors is null)
        {
            throw new ArgumentNullException(
                nameof(errors),
                "A Validation can't be constructed as Invalid with a null error");
        }

        return new Validation<TValid, TInvalid>(
            valid: default!,
            errors: ErrorList<TInvalid>.From(errors));
    }

    /// <summary>
    ///     Constructs a <see cref="Validation{T,E}" /> in the `Invalid` state.
    /// </summary>
    /// <param name="errors"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="InvalidOperationException">When <paramref name="errors" /> is empty.</exception>
    public static Validation<TValid, TInvalid> Invalid(IEnumerable<TInvalid> errors)
    {
        if (errors is null)
        {
            throw new ArgumentNullException(
                nameof(errors),
                "A Validation can't be constructed as Invalid with a null error");
        }

        return new Validation<TValid, TInvalid>(
            valid: default!,
            errors: ErrorList<TInvalid>.From(errors));
    }

    /// <summary>
    ///     Constructs a <see cref="Validation{T,E}" /> from errors we already collected.
    /// </summary>
    internal static Validation<TValid, TInvalid> Invalid(ErrorList<TInvalid> errors) =>
        new(valid: default!, errors: errors);

    /// <summary>
    ///     Returns <c>true</c> if the <see cref="Validation{TValid,TInvalid}" /> is in a Valid state
    ///     and assigns the value to <paramref name="valid" />; returns <c>false</c> otherwise and
    ///     assigns the errors to <paramref name="invalid" />.
    /// </summary>
    /// <remarks>
    ///     When it's valid, <paramref name="invalid" /> is empty.
    /// </remarks>
    public bool TryGet(
        [NotNullWhen(true)] out TValid? valid,
        out ErrorList<TInvalid> invalid)
    {
        if (IsValid)
        {
            valid = _value;
            invalid = default;
            return true;
        }

        valid = default;
        invalid = _errors;
        return false;
    }

    /// <summary>
    ///     Runs the `Valid` func if `Valid`, runs `Invalid` otherwise.
    /// </summary>
    public readonly R Match<R>(Func<TValid, R> Valid, Func<ErrorList<TInvalid>, R> Invalid) =>
        IsValid ? Valid(_value) : Invalid(_errors);

    /// <inheritdoc />
    public override string ToString()
        => IsValid
            ? $"Valid({_value})"
            : $"Invalid([{string.Join(", ", _errors)}])";

    /// <inheritdoc />
    public override int GetHashCode() => Match(
        Invalid: errs => errs.GetHashCode(),
        Valid: t => t.GetHashCode());

    /// <summary>
    ///     Implicitly converts from an error to the <c>Validation</c> as an <c>Invalid</c>/
    /// </summary>
    public static implicit operator Validation<TValid, TInvalid>(TInvalid error)
        => Invalid(error);

    /// <summary>
    ///     Implicitly converts from a value to the <c>Validation</c> as a <c>Valid</c>.
    /// </summary>
    public static implicit operator Validation<TValid, TInvalid>(TValid value) => Valid(value);

    /// <summary>
    ///     Implicitly converts from a <see cref="Validation.Valid{T}" /> to a <see cref="Validation{T,E}" />
    ///     in the <c>Valid</c> state.
    /// </summary>
    public static implicit operator Validation<TValid, TInvalid>(Validation.Valid<TValid> valid) =>
        Valid(valid.Value);

    /// <summary>
    ///     Implicitly converts from a <see cref="Validation.Invalid{E}" /> to a <see cref="Validation{T,E}" />
    ///     in the <c>Invalid</c> state.
    /// </summary>
    public static implicit operator Validation<TValid, TInvalid>(Validation.Invalid<TInvalid> valid) =>
        Invalid(valid.Errors);

    /// <summary>
    ///     Converts a validation that can't fail to a validation with any error type.
    /// </summary>
    public static implicit operator Validation<TValid, TInvalid>(
        Validation<TValid, Infallible> validation) =>
        new(validation._value, errors: default);
}

/// <summary>
///     Validation extensions.
/// </summary>
public static partial class Validation
{
    /// <summary>
    ///     Represents a Valid state.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public struct Valid<T>(T value)
        where T : notnull
    {
        /// <summary>
        ///     The valid value.
        /// </summary>
        internal readonly T Value = value;
    }

    /// <summary>
    ///     Represents an invalid value.
    /// </summary>
    /// <typeparam name="E"></typeparam>
    public struct Invalid<E>
        where E : notnull
    {
        /// <summary>
        ///     The error list.
        /// </summary>
        internal readonly ErrorList<E> Errors;

        /// <summary>
        ///     Constructs an <see cref="Invalid{E}" /> with an error list.
        /// </summary>
        /// <param name="errors"></param>
        public Invalid(IEnumerable<E> errors)
        {
            Errors = ErrorList<E>.From(errors);
        }

        /// <summary>
        ///     Constructs an <see cref="Invalid{E}" /> with a single error.
        /// </summary>
        /// <param name="error"></param>
        public Invalid(E error)
        {
            Errors = new ErrorList<E>(error);
        }
    }
}

/// <summary>
///     Bakes the error type into <see cref="Validation{T,E}" />..
/// </summary>
/// <remarks>
///     This exists as a way around sub-par C# type inferencing. Use it bake/encode a failure
///     type when constructing a `Valid` out out of a delegate to avoid having to specify the
///     delegate `Func` type.
/// </remarks>
/// <typeparam name="E"></typeparam>
public static class BakeErr<E>
    where E : notnull
{
    /// <summary>
    ///     Creates a <see cref="Validation{T,E}" /> in the `Valid` state.
    /// </summary>
    public static Validation<T, E> Valid<T>(T t)
        where T : notnull
        => Validation<T, E>.Valid(t);
}

/// <summary>
///     Bakes the valid type into <see cref="Validation{T,E}" />.
/// </summary>
/// <remarks>
///     This exists as a way around sub-par C# type inference. Use it bake/encode a failure
///     type when constructing a `Valid` out out of a delegate to avoid having to specify the
///     delegate `Func` type.
/// </remarks>
/// <typeparam name="T"></typeparam>
public static class BakeValid<T>
    where T : notnull
{
    /// <summary>
    ///     Creates a <see cref="Validation{T,E}" /> in the `Invalid` state.
    /// </summary>
    public static Validation<T, E> Invalid<E>(E e)
        where E : notnull
        => Validation<T, E>.Invalid(e);

    /// <summary>
    ///     Creates a <see cref="Validation{T,E}" /> in the `Invalid` state.
    /// </summary>
    public static Validation<T, E> Invalid<E>(IEnumerable<E> e)
        where E : notnull
        => Validation<T, E>.Invalid(e);
}
