using System.Diagnostics;
using System.Runtime.CompilerServices;
using FxKit.CompilerServices;

namespace FxKit;

public static partial class Validation
{
    /// <summary>
    ///     Returns the value of a validation that can't fail.
    /// </summary>
    /// <remarks>
    ///     A <c>default</c> validation is <c>Valid</c> with a <c>default</c> value, so this returns
    ///     <c>default</c> for it.
    /// </remarks>
    [DebuggerHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GenerateTransformer]
    public static TValid IntoValid<TValid>(this Validation<TValid, Infallible> source)
        where TValid : notnull =>
        source.ValueOrDefault;
}
