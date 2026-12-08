namespace FxKit;

/// <summary>
///     A type with no values, for the side of a <see cref="Result{T,E}" /> or
///     <see cref="Validation{T,E}" /> that can't happen. For example, a
///     <c>Result&lt;Report, Infallible&gt;</c> is always <c>Ok</c>.
/// </summary>
/// <remarks>
///     Since nothing can construct it, a result with an <c>Infallible</c> error converts implicitly
///     to a result with any error type. It's the same idea as Rust's <c>std::convert::Infallible</c>.
/// </remarks>
// ReSharper disable once ClassCannotBeInstantiated
public sealed class Infallible
{
    private Infallible()
    {
    }
}
