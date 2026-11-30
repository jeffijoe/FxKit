using Microsoft.CodeAnalysis;

namespace FxKit.CompilerServices.Models;

/// <summary>
///     Describes a parameter in its basic form.
/// </summary>
/// <param name="FullyQualifiedTypeName">
///     The fully qualified type name of the parameter.
/// </param>
/// <param name="Identifier">
///     The name of the parameter.
/// </param>
/// <param name="RequiresAdditionalNullableAnnotation">
///     Whether the parameter requires printing an additional `?`.
///     This may be false in case the <see cref="FullyQualifiedTypeName" /> already includes
///     the `?`, such as for value types.
/// </param>
internal sealed record BasicParameter(
    string FullyQualifiedTypeName,
    string Identifier,
    bool RequiresAdditionalNullableAnnotation)
{
    /// <summary>
    ///     Converts a <see cref="IParameterSymbol" /> to a <see cref="BasicParameter" />.
    /// </summary>
    /// <param name="symbol">
    ///     The parameter to convert.
    /// </param>
    /// <returns></returns>
    internal static BasicParameter FromSymbol(IParameterSymbol symbol) =>
        FromType(
            symbol.Type,
            symbol.Name,
            isAnnotated: symbol.NullableAnnotation is NullableAnnotation.Annotated);

    /// <summary>
    ///     Creates a <see cref="BasicParameter" /> from the parameter's type and name.
    /// </summary>
    /// <param name="type">
    ///     The parameter's type. A top-level `?` on a reference type isn't part of it, so
    ///     <paramref name="isAnnotated" /> has to say whether there is one.
    /// </param>
    /// <param name="identifier">
    ///     The name of the parameter.
    /// </param>
    /// <param name="isAnnotated">
    ///     Whether the parameter's type is written with a `?`.
    /// </param>
    /// <returns></returns>
    internal static BasicParameter FromType(ITypeSymbol type, string identifier, bool isAnnotated)
    {
        var fullyQualifiedTypeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        // If the type is a nullable value type, the type name will include a `?` as well, in which
        // case we won't need to write an additional token when printing.
        var requiresAdditionalNullableAnnotation =
            isAnnotated &&
            fullyQualifiedTypeName[^1] != '?';

        return new BasicParameter(
            FullyQualifiedTypeName: fullyQualifiedTypeName,
            Identifier: identifier,
            RequiresAdditionalNullableAnnotation: requiresAdditionalNullableAnnotation);
    }
}
