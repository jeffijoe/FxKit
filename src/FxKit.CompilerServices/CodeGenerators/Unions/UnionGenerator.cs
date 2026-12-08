using System.Runtime.CompilerServices;
using FxKit.CompilerServices.Models;
using FxKit.CompilerServices.Utilities;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FxKit.CompilerServices.CodeGenerators.Unions;

/// <summary>
///     Generates a Discriminated Union using nested records inside a partial record tagged
///     with the [Union] attribute.
/// </summary>
[Generator]
public class UnionGenerator : IIncrementalGenerator
{
    /// <summary>
    ///     The namespace of the Union attribute.
    /// </summary>
    public const string UnionAttrNamespace = "FxKit.CompilerServices";

    /// <summary>
    ///     The type name of the Union attribute.
    /// </summary>
    public const string UnionAttrTypeName = "UnionAttribute";

    /// <summary>
    ///     The fully qualified name of the Union attribute.
    /// </summary>
    public const string UnionAttrName = UnionAttrNamespace + "." + UnionAttrTypeName;

    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Records that might be unions. We only return the node, so for a file that didn't
        // change, Roslyn gets the same node and skips the steps after this one.
        var candidates = context.SyntaxProvider.CreateSyntaxProvider(
            predicate: static (node, _) => IsSyntaxTargetForGeneration(node),
            transform: static (ctx, _) => Unsafe.As<RecordDeclarationSyntax>(ctx.Node));

        // A fingerprint of everything outside a union's own file that its transform reads. The
        // transform never uses it; it only decides when the transform has to run again.
        var declarations = context.SyntaxProvider.CreateSyntaxProvider(
                predicate: static (node, _) => node is CompilationUnitSyntax,
                transform: static (ctx, _) => Unsafe.As<CompilationUnitSyntax>(ctx.Node))
            .Select(static (root, ct) => DeclarationFingerprint.From(root, ct))
            .Collect();

        // The compilation options, the assembly name and the references, which can also change
        // which type a name refers to.
        var compilationFingerprint = context.CompilationProvider.Select(static (compilation, _) =>
            new CompilationFingerprint(compilation));

        var dependencies = declarations
            .Combine(compilationFingerprint)
            .Select(static (tuple, _) => new DependencyFingerprint(
                Declarations: new EquatableArray<DeclarationFingerprint>(tuple.Left.ToArray()),
                Compilation: tuple.Right));

        var compilation =
            context.CompilationProvider.Select(static (compilation, _) =>
                new WeakCompilation(compilation));

        var unionsToGenerate = candidates
            .Combine(dependencies)
            .Combine(compilation)
            .WithComparer(IgnoreCompilationComparer.Instance)
            .Select(static (input, ct) => Transform(input.Item1.Item1, input.Item2.Get(), ct))
            .WithTrackingName("UnionTransform");

        // Generate source.
        context.RegisterSourceOutput(
            unionsToGenerate,
            static (ctx, union) => Execute(ctx, union));
    }

    /// <summary>
    ///     Whether this one declaration might give the record's instances state.
    /// </summary>
    internal static bool DeclarationHasState(RecordDeclarationSyntax declaration)
    {
        // Primary constructor parameters become properties with backing fields.
        if (declaration.ParameterList is { Parameters.Count: > 0 })
        {
            return true;
        }

        foreach (var member in declaration.Members)
        {
            if (!IsStateless(member))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Binds the candidate, and transforms it when it has FxKit's union attribute.
    /// </summary>
    private static UnionGeneration? Transform(
        RecordDeclarationSyntax recordDeclaration,
        Compilation compilation,
        CancellationToken cancellationToken)
    {
        var semanticModel = compilation.GetSemanticModel(recordDeclaration.SyntaxTree);
        var recordSymbol = semanticModel.GetDeclaredSymbol(recordDeclaration, cancellationToken);
        if (recordSymbol is null ||
            !IsUnionDeclaration(recordDeclaration, recordSymbol, cancellationToken))
        {
            return null;
        }

        return TransformUnionGeneration(
            recordDeclaration,
            recordSymbol,
            semanticModel,
            cancellationToken);
    }

    /// <summary>
    ///     Whether this is the declaration with the union attribute, which is the one that
    ///     declares the union's members. Members in other partial declarations aren't part of
    ///     the union.
    /// </summary>
    private static bool IsUnionDeclaration(
        RecordDeclarationSyntax recordDeclaration,
        INamedTypeSymbol recordSymbol,
        CancellationToken cancellationToken)
    {
        foreach (var attribute in recordSymbol.GetAttributes())
        {
            // The symbol has the attributes of every partial declaration, so we only count the
            // ones on the declaration being checked.
            if (attribute.ApplicationSyntaxReference is { } reference &&
                reference.SyntaxTree == recordDeclaration.SyntaxTree &&
                IsUnionAttribute(attribute.AttributeClass) &&
                reference.GetSyntax(cancellationToken).Parent?.Parent == recordDeclaration)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Whether the class is the union attribute. A nested or generic class with the same name
    ///     doesn't count.
    /// </summary>
    private static bool IsUnionAttribute(INamedTypeSymbol? attributeClass) =>
        attributeClass is { Arity: 0, ContainingType: null, MetadataName: UnionAttrTypeName } &&
        attributeClass.ContainingNamespace?.ToDisplayString() == UnionAttrNamespace;

    /// <summary>
    ///     Transforms the context into a union to generate.
    /// </summary>
    private static UnionGeneration? TransformUnionGeneration(
        RecordDeclarationSyntax recordDeclaration,
        INamedTypeSymbol recordSymbol,
        SemanticModel semanticModel,
        CancellationToken cancellationToken)
    {
        // Check that the record does not declare a base type.
        // The fastest way to do this is to check if there are any nodes in the base type list,
        // it is not 100% accurate however it is fast to check.
        if (recordDeclaration.BaseList is { Types.Count: > 0 })
        {
            // If the base type is not System.Object, then it is something user-defined.
            if (recordSymbol is { BaseType.SpecialType: not SpecialType.System_Object })
            {
                return null;
            }
        }

        using var constructors = new ImmutableArrayBuilder<UnionMember>();

        // Every case inherits the union's instance state, so cases can't share an instance
        // when the union itself has state.
        var unionHasInstanceState = HasInstanceState(recordSymbol, cancellationToken);

        var hasGenericMembers = false;
        foreach (var nestedRecordDecl in recordDeclaration.Members.OfType<RecordDeclarationSyntax>())
        {
            // Only include if partial.
            if (!nestedRecordDecl.Modifiers.Any(SyntaxKind.PartialKeyword))
            {
                continue;
            }

            var constructorParameters =
                nestedRecordDecl.ParameterList is { Parameters.Count: > 0 } parameterList
                    ? CollectPrimaryConstructorParameters(
                        parameterList,
                        semanticModel,
                        cancellationToken)
                    : EquatableArray<BasicParameter>.Empty;

            // Check if we have generic members.
            if (!hasGenericMembers)
            {
                hasGenericMembers = nestedRecordDecl.TypeParameterList is { Parameters.Count: > 0 };
            }

            // A generic member works too: .NET keeps one static field per constructed type, so
            // `Empty<int>` and `Empty<string>` each get their own shared instance.
            var memberName = nestedRecordDecl.Identifier.ValueText;
            var memberArity = nestedRecordDecl.TypeParameterList?.Parameters.Count ?? 0;
            var canShareInstance =
                !unionHasInstanceState &&
                constructorParameters.Length == 0 &&
                recordSymbol.GetTypeMembers(memberName, memberArity) is [var memberSymbol] &&
                !HasInstanceState(memberSymbol, cancellationToken);

            constructors.Add(
                new UnionMember(
                    MemberName: memberName,
                    MemberNameWithSignature: TypeHierarchyHelper.GetIdentifierWithSignature(
                        nestedRecordDecl),
                    Parameters: constructorParameters,
                    CanShareInstance: canShareInstance));
        }

        var ancestorTypeHierarchy = TypeHierarchyHelper.GetTypeHierarchy(recordDeclaration);

        return new UnionGeneration(
            Accessibility: SyntaxFacts.GetText(recordSymbol.DeclaredAccessibility),
            UnionName: recordSymbol.Name,
            UnionNameWithSignature: TypeHierarchyHelper.GetIdentifierWithSignature(recordDeclaration),
            HintName: recordSymbol.GetFullyQualifiedMetadataName(),
            HasGenericMembers: hasGenericMembers,
            UnionNamespace: recordSymbol.ContainingNamespace.ToNonGlobalDisplayName(),
            AncestorTypeHierarchy: ancestorTypeHierarchy,
            Members: new EquatableArray<UnionMember>(constructors.ToArray()));
    }

    /// <summary>
    ///     Whether any partial declaration of the type might give its instances state.
    /// </summary>
    /// <remarks>
    ///     We only read syntax, because asking the symbol for its members makes Roslyn build all of
    ///     them, including the ones it generates for records, and the transform runs again whenever
    ///     a declaration changes. For example, that alone made a project with 300 unions take twice
    ///     as long per run.
    ///     <para />
    ///     We err on the side of "has state": anything we don't recognize as stateless counts.
    /// </remarks>
    private static bool HasInstanceState(INamedTypeSymbol symbol, CancellationToken cancellationToken)
    {
        foreach (var reference in symbol.DeclaringSyntaxReferences)
        {
            // This only narrows the type, because we only pass in union records and their members.
            if (reference.GetSyntax(cancellationToken) is not RecordDeclarationSyntax declaration)
            {
                return true;
            }

            if (DeclarationHasState(declaration))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Whether the member can't hold any per-instance state.
    /// </summary>
    private static bool IsStateless(MemberDeclarationSyntax member)
    {
        if (member.Modifiers.Any(SyntaxKind.StaticKeyword) ||
            member.Modifiers.Any(SyntaxKind.ConstKeyword))
        {
            return true;
        }

        return member switch
        {
            // Methods and nested types don't add fields.
            MethodDeclarationSyntax or
                OperatorDeclarationSyntax or
                ConversionOperatorDeclarationSyntax or
                BaseTypeDeclarationSyntax or
                DelegateDeclarationSyntax => true,

            // `string Message => "...";` is computed, unless it uses the `field` keyword.
            BasePropertyDeclarationSyntax property => IsComputedProperty(property),

            // Fields, event fields, constructors (which could have side effects), and anything else.
            _ => false
        };
    }

    /// <summary>
    ///     Whether the property is computed on every read, so it has no backing field.
    /// </summary>
    private static bool IsComputedProperty(BasePropertyDeclarationSyntax property)
    {
        if (property is PropertyDeclarationSyntax { Initializer: not null })
        {
            return false;
        }

        if (property.AccessorList is { } accessors)
        {
            foreach (var accessor in accessors.Accessors)
            {
                // An accessor without a body, like `get;`, is an auto-property.
                if (accessor.Body is null && accessor.ExpressionBody is null)
                {
                    return false;
                }
            }
        }

        // The `field` keyword gives the property a backing field.
        return !property.DescendantNodes().Any(static n => n.IsKind(SyntaxKind.FieldExpression));
    }

    /// <summary>
    ///     Collects the parameters of a union member's primary constructor.
    /// </summary>
    /// <remarks>
    ///     We read the parameters from syntax and only bind their types, because asking the symbol
    ///     for its constructors makes Roslyn build every member it generates for the record, and
    ///     the transform runs again whenever a declaration changes. That's why a member's parameters
    ///     have to be declared in the same partial declaration as the union.
    /// </remarks>
    private static EquatableArray<BasicParameter> CollectPrimaryConstructorParameters(
        ParameterListSyntax parameterList,
        SemanticModel semanticModel,
        CancellationToken cancellationToken)
    {
        using var parameters = new ImmutableArrayBuilder<BasicParameter>();
        foreach (var parameter in parameterList.Parameters)
        {
            // Record parameters always have a type, so this only narrows it.
            if (parameter.Type is not { } typeSyntax ||
                semanticModel.GetTypeInfo(typeSyntax, cancellationToken).Type is not { } type)
            {
                continue;
            }

            // Binding the type syntax drops the top-level `?`, like the one in `string?`, so we
            // read it from the syntax. Roslyn tracks this in
            // https://github.com/dotnet/roslyn/issues/35033.
            parameters.Add(
                BasicParameter.FromType(
                    type,
                    parameter.Identifier.ValueText,
                    isAnnotated: typeSyntax is NullableTypeSyntax));
        }

        return new EquatableArray<BasicParameter>(parameters.ToArray());
    }

    /// <summary>
    ///     Only include type declarations that are records which have the "partial" modifier
    ///     and do not have the "sealed" modifier.
    /// </summary>
    /// <param name="node"></param>
    /// <returns></returns>
    private static bool IsSyntaxTargetForGeneration(SyntaxNode node)
    {
        if (node is not RecordDeclarationSyntax
            {
                // A union needs the attribute.
                AttributeLists.Count: > 0,
                // Less than or exactly 2 modifiers (access + partial).
                Modifiers.Count: <= 2
            } recordDecl)
        {
            return false;
        }

        // Don't allow parameters in the primary constructor.
        if (recordDecl.ParameterList?.Parameters.Count > 0)
        {
            return false;
        }

        var isPartial = false;
        foreach (var modifier in recordDecl.Modifiers)
        {
            if (modifier.IsKind(SyntaxKind.PartialKeyword))
            {
                isPartial = true;
            }

            // Sealed? Bail.
            if (modifier.IsKind(SyntaxKind.SealedKeyword))
            {
                return false;
            }
        }

        // It only matches if the type is marked as partial.
        return isPartial;
    }

    /// <summary>
    ///     Generates the source code for the union.
    /// </summary>
    /// <param name="ctx"></param>
    /// <param name="union"></param>
    /// <exception cref="NotImplementedException"></exception>
    private static void Execute(SourceProductionContext ctx, UnionGeneration? union)
    {
        if (union is null)
        {
            return;
        }

        var source = UnionSyntaxBuilder.GenerateUnionMembers(union);
        ctx.AddSource($"{union.HintName}.g.cs", source);
    }
}

/// <summary>
///     A union to generate.
/// </summary>
/// <param name="Accessibility">
///     Declared accessibility of the union.
/// </param>
/// <param name="UnionName">
///     The name of the union type.
/// </param>
/// <param name="UnionNameWithSignature">
///     The name of the union type, including any type parameters.
/// </param>
/// <param name="UnionNamespace">
///     The containing namespace of the union. If <c>null</c>, the union is in the global namespace.
/// </param>
/// <param name="HintName">
///     A hint name used for the generated file.
/// </param>
/// <param name="HasGenericMembers">
///     Whether the union has any members that are generic.
///     This information is needed so we can skip generating the `Match` method.
/// </param>
/// <param name="AncestorTypeHierarchy">
///     The type hierarchy of the union, excluding the union itself.
/// </param>
/// <param name="Members">
///     The union member constructors.
/// </param>
internal record UnionGeneration(
    string Accessibility,
    string UnionName,
    string UnionNameWithSignature,
    string? UnionNamespace,
    string HintName,
    bool HasGenericMembers,
    EquatableArray<TypeHierarchyNode> AncestorTypeHierarchy,
    EquatableArray<UnionMember> Members);

/// <summary>
///     A union member.
/// </summary>
/// <param name="CanShareInstance">
///     Whether the member has no state, so <c>Of()</c> can return one shared instance.
/// </param>
internal record UnionMember(
    string MemberName,
    string MemberNameWithSignature,
    EquatableArray<BasicParameter> Parameters,
    bool CanShareInstance);
