namespace FxKit;

/// <summary>
///     A type with no values, for the side of a <see cref="Result{T,E}" /> or
///     <see cref="Validation{T,E}" /> that can't happen. For example, a
///     <c>Result&lt;Report, Never&gt;</c> is always <c>Ok</c>, and a
///     <c>Result&lt;Never, ReportError&gt;</c> is always <c>Err</c>.
/// </summary>
/// <remarks>
///     Since nothing can construct it, a result with a <c>Never</c> error converts implicitly to a
///     result with any error type, and a result with a <c>Never</c> Ok value converts to one with
///     any Ok type. It's the same idea as Rust's never type <c>!</c>.
/// </remarks>
// ReSharper disable once ClassCannotBeInstantiated
public sealed class Never
{
    private Never()
    {
    }
}
