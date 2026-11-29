using System.Collections.Immutable;
using FxKit.CompilerServices.CodeGenerators.Lambdas;
using FxKit.CompilerServices.Utilities;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace FxKit.CompilerServices.Analyzers;

/// <summary>
///     Analyzer that checks whether any of the codegen attributes are used on non-partial types.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class LambdaAttributeAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
    [
        DiagnosticsDescriptors.LambdaAttributeCannotBeUsedOnNonStaticMethods,
        DiagnosticsDescriptors.LambdaHasTooManyParameters
    ];

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            AnalyzeNode,
            SyntaxKind.MethodDeclaration);
        context.RegisterSymbolAction(
            AnalyzeParameterCount,
            SymbolKind.NamedType,
            SymbolKind.Method);
    }

    /// <summary>
    ///     Reports a <c>[Lambda]</c> target with more parameters than a <c>Func</c> can take. The
    ///     generator skips those, so without this, <c>λ</c> would just be missing.
    /// </summary>
    private static void AnalyzeParameterCount(SymbolAnalysisContext ctx)
    {
        var hasLambdaAttribute = ctx.Symbol.GetAttributes()
            .Any(static a => a.AttributeClass?.ToDisplayString() == LambdaGenerator.LambdaAttrName);
        if (!hasLambdaAttribute)
        {
            return;
        }

        // Like the generator, we use the first public constructor of a type.
        int? parameterCount = ctx.Symbol switch
        {
            IMethodSymbol method => method.Parameters.Length,

            INamedTypeSymbol type =>
                type.InstanceConstructors
                    .FirstOrDefault(static c => c.DeclaredAccessibility == Accessibility.Public)
                    ?.Parameters.Length,

            _ => null
        };

        if (parameterCount > SourceGenerationHelper.MaxLambdaParameters)
        {
            ctx.ReportDiagnostic(
                Diagnostic.Create(
                    DiagnosticsDescriptors.LambdaHasTooManyParameters,
                    ctx.Symbol.Locations.FirstOrDefault(),
                    ctx.Symbol.Name,
                    parameterCount));
        }
    }

    /// <summary>
    ///     Analyzes the node to check if it contains any attribute that requires it to be marked
    ///     as a partial type.
    /// </summary>
    /// <param name="ctx"></param>
    private void AnalyzeNode(SyntaxNodeAnalysisContext ctx)
    {
        var methodDecl = (MethodDeclarationSyntax)ctx.Node;

        // It has the static keyword, so even if it's not a lambda, we don't have
        // anything to report.
        if (methodDecl.Modifiers.Any(SyntaxKind.StaticKeyword))
        {
            return;
        }

        // No attributes, so no reason to analyze.
        if (methodDecl.AttributeLists.Count == 0)
        {
            return;
        }

        var semanticModel = ctx.SemanticModel;
        if (SemanticModelHelper.ContainsExactAttribute(
                methodDecl.AttributeLists,
                semanticModel,
                LambdaGenerator.LambdaAttrName))
        {
            ctx.ReportDiagnostic(
                Diagnostic.Create(
                    DiagnosticsDescriptors.LambdaAttributeCannotBeUsedOnNonStaticMethods,
                    methodDecl.Identifier.GetLocation(),
                    DiagnosticSeverity.Error));
        }
    }
}
