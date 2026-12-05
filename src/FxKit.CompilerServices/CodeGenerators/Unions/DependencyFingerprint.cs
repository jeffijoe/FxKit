using System.Buffers;
using System.Text;
using FxKit.CompilerServices.Utilities;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace FxKit.CompilerServices.CodeGenerators.Unions;

/// <summary>
///     A fingerprint of everything outside a union's own file that its transform reads. We only
///     use it to tell whether that changed: when it and the union's file are the same as in the
///     previous run, the transform would give the same result, so it doesn't run again.
/// </summary>
/// <remarks>
///     The transform looks up which type the union attribute and each parameter type refer to,
///     which Roslyn calls binding, and reads the other partial declarations of the union and its
///     members. For example, a parameter typed `Amount` could refer to `App.Amount` or
///     `Money.Amount`. Which one it is only depends on the declared namespaces and types, the
///     using directives, the references and the compilation options, and never on member bodies.
///     That means adding a statement to a method in another file doesn't change the fingerprint,
///     but adding a class does.
/// </remarks>
internal sealed record DependencyFingerprint(
    EquatableArray<DeclarationFingerprint> Declarations,
    CompilationFingerprint Compilation);

/// <summary>
///     A fingerprint of a file's declarations, without member bodies.
/// </summary>
/// <remarks>
///     It includes extern aliases, using directives, assembly attributes, namespace names, every
///     type and delegate declaration up to its body, whether the file has top-level statements
///     (which declare <c>Program</c>), and whether each record declaration gives its instances
///     state.
/// </remarks>
/// <param name="Text">
///     The entries joined into 1 string. A string is 1 object per file, and comparing 2 of them
///     is a single vectorized check.
/// </param>
internal sealed record DeclarationFingerprint(string Text)
{
    /// <summary>
    ///     The largest builder we put back in the pool, in characters, so 1 big file doesn't keep
    ///     a lot of memory alive.
    /// </summary>
    private const int MaxPooledBuilderCapacity = 16 * 1024;

    /// <summary>
    ///     Builders to reuse, since a first run creates 1 fingerprint per file, and the builder's
    ///     chunks would otherwise be most of what that allocates.
    /// </summary>
    private static readonly ObjectPool<StringBuilder> builderPool =
        new(static () => new StringBuilder());

    /// <summary>
    ///     Creates the fingerprint of the file with this root.
    /// </summary>
    public static DeclarationFingerprint From(
        CompilationUnitSyntax root,
        CancellationToken cancellationToken)
    {
        var text = root.SyntaxTree.GetText(cancellationToken);
        var builder = builderPool.Allocate();
        var buffer = ArrayPool<char>.Shared.Rent(256);
        try
        {
            AddImports(root.Externs, root.Usings);
            foreach (var attributeList in root.AttributeLists)
            {
                Add(attributeList.Span);
            }

            // The root's members are what the file declares outside any block namespace: types,
            // delegates, top-level statements and namespaces. With a file-scoped namespace,
            // that's the namespace, and the types are its members.
            AddMembers(root.Members);
            return new DeclarationFingerprint(builder.ToString());
        }
        finally
        {
            ArrayPool<char>.Shared.Return(buffer);

            // We don't *have* to return the builder, since `Allocate` creates a new one when the
            // pool is empty.
            if (builder.Capacity <= MaxPooledBuilderCapacity)
            {
                builder.Clear();
                builderPool.Free(builder);
            }
        }

        // We put each entry's length before it in the string, so we always know where an entry
        // ends and the next one starts. A separator like a newline only does that when no entry
        // can contain it, and a declaration over several lines contains newlines. For example,
        // adding `a\nb` once, or adding `a` and then `b`:
        //
        //   Added         With newlines   With lengths
        //   "a\nb"        "a\nb"          "3:a\nb"
        //   "a", "b"      "a\nb"          "1:a1:b"
        //
        // Real declarations are unlikely to line up like that, but with the lengths we don't
        // have to worry about it. Without this, we'd potentially miss a legit change.
        void Add(TextSpan span)
        {
            if (buffer.Length < span.Length)
            {
                ArrayPool<char>.Shared.Return(buffer);
                buffer = ArrayPool<char>.Shared.Rent(span.Length);
            }

            text.CopyTo(
                sourceIndex: span.Start,
                destination: buffer,
                destinationIndex: 0,
                count: span.Length);
            builder.Append(span.Length)
                .Append(':')
                .Append(value: buffer, startIndex: 0, charCount: span.Length);
        }

        // Markers ensure that moving types between scopes don't result in the same string.
        // This is needed because we don't otherwise track the type hierarchy.
        void AddMarker(string marker) =>
            builder.Append(marker.Length).Append(':').Append(marker);

        void AddImports(
            SyntaxList<ExternAliasDirectiveSyntax> externs,
            SyntaxList<UsingDirectiveSyntax> usings)
        {
            // An extern alias, like `extern alias Lib;`, names a reference, so code can tell
            // apart types with the same name from 2 assemblies, like `Lib::Money.Amount`.
            foreach (var externAlias in externs)
            {
                Add(externAlias.Span);
            }

            foreach (var usingDirective in usings)
            {
                Add(usingDirective.Span);
            }
        }

        void AddMembers(SyntaxList<MemberDeclarationSyntax> members)
        {
            var hasGlobalStatements = false;
            foreach (var member in members)
            {
                cancellationToken.ThrowIfCancellationRequested();
                switch (member)
                {
                    // A file can have several namespaces, and a block namespace can contain
                    // other namespaces.
                    case BaseNamespaceDeclarationSyntax ns:
                        AddMarker("namespace");
                        Add(ns.Name.Span);
                        AddImports(ns.Externs, ns.Usings);
                        AddMembers(ns.Members);
                        AddMarker("}");
                        break;

                    case BaseTypeDeclarationSyntax type:
                        // We add the declaration up to its body, since that has everything that
                        // can change which type a name refers to: the attributes, modifiers, name, type
                        // parameters, primary constructor parameters, base list and constraints.
                        // For example, in `public record Amount(decimal Value) : IAmount { ... }`
                        // that's everything before the `{`. A declaration without a body, like
                        // `record Amount(decimal Value);`, has no brace token; its span is
                        // empty, so we'll add all of it. A brace that's missing in broken code
                        // also has an empty span.
                        var bodyStart = type.OpenBraceToken.Span.IsEmpty
                            ? type.Span.End
                            : type.OpenBraceToken.SpanStart;
                        Add(TextSpan.FromBounds(type.SpanStart, bodyStart));

                        if (type is RecordDeclarationSyntax record)
                        {
                            AddMarker(UnionGenerator.DeclarationHasState(record) ? "state" : "no state");
                        }

                        if (type is TypeDeclarationSyntax typeDeclaration)
                        {
                            AddMembers(typeDeclaration.Members);
                        }

                        AddMarker("}");
                        break;

                    case DelegateDeclarationSyntax:
                        Add(member.Span);
                        break;

                    case GlobalStatementSyntax:
                        hasGlobalStatements = true;
                        break;
                }
            }

            if (hasGlobalStatements)
            {
                AddMarker("top-level statements");
            }
        }
    }
}

/// <summary>
///     A fingerprint of the parts of the compilation, besides the syntax trees, that can change
///     which type a name refers to.
/// </summary>
internal sealed class CompilationFingerprint : IEquatable<CompilationFingerprint>
{
    private readonly CompilationOptions  _options;
    private readonly string?             _assemblyName;
    private readonly MetadataReference[] _references;

    /// <summary>
    ///     Creates the fingerprint of the compilation.
    /// </summary>
    public CompilationFingerprint(Compilation compilation)
    {
        _options = compilation.Options;
        _assemblyName = compilation.AssemblyName;
        _references = [.. compilation.References];
    }

    /// <inheritdoc />
    public bool Equals(CompilationFingerprint? other)
    {
        if (other is null ||
            !_options.Equals(other._options) ||
            _assemblyName != other._assemblyName ||
            _references.Length != other._references.Length)
        {
            return false;
        }

        // We compare references by instance, since `MetadataReference` doesn't have value
        // equality. A compilation that only changes syntax trees, like one from
        // `ReplaceSyntaxTree`, keeps the same instances. A new instance for the same assembly
        // only makes the transform run again.
        for (var i = 0; i < _references.Length; i++)
        {
            if (!ReferenceEquals(_references[i], other._references[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as CompilationFingerprint);

    /// <inheritdoc />
    public override int GetHashCode() => _references.Length;
}

/// <summary>
///     Holds the compilation without keeping it alive.
/// </summary>
/// <remarks>
///     Roslyn keeps the previous input when <see cref="IgnoreCompilationComparer" /> says it's
///     equal, so a strong reference would keep an old compilation alive. A weak reference avoids
///     that, and it's safe because the transform only runs for an input from the current run,
///     while the driver still holds that compilation.
/// </remarks>
internal sealed class WeakCompilation(Compilation compilation)
{
    private readonly WeakReference<Compilation> _compilation = new(compilation);

    /// <summary>
    ///     Gets the compilation, which is always alive while the driver runs.
    /// </summary>
    public Compilation Get() =>
        _compilation.TryGetTarget(out var compilation)
            ? compilation
            : throw new InvalidOperationException(
                "The compilation was collected before the transform ran.");
}

/// <summary>
///     Compares a union candidate and its dependency fingerprint, and ignores the compilation, so
///     the transform only runs again when one of them changed.
/// </summary>
internal sealed class IgnoreCompilationComparer
    : IEqualityComparer<((RecordDeclarationSyntax, DependencyFingerprint), WeakCompilation)>
{
    /// <summary>
    ///     The only instance, since the comparer has no state.
    /// </summary>
    public static readonly IgnoreCompilationComparer Instance = new();

    /// <inheritdoc />
    public bool Equals(
        ((RecordDeclarationSyntax, DependencyFingerprint), WeakCompilation) x,
        ((RecordDeclarationSyntax, DependencyFingerprint), WeakCompilation) y) =>
        x.Item1.Item1 == y.Item1.Item1 && x.Item1.Item2.Equals(y.Item1.Item2);

    /// <inheritdoc />
    public int GetHashCode(((RecordDeclarationSyntax, DependencyFingerprint), WeakCompilation) obj) =>
        obj.Item1.Item1.GetHashCode();
}
