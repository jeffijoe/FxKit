using BenchmarkDotNet.Attributes;
using FxKit.CompilerServices;
using FxKit.CompilerServices.CodeGenerators.Unions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace FxKit.Benchmarks.Generators;

/// <summary>
///     Measures the union generator on a project with many unions, both for a first run and for
///     the run after an edit, which is what the editor does on every keystroke.
/// </summary>
[MemoryDiagnoser]
public class UnionGeneratorBenchmarks
{
    private static readonly MetadataReference[] References =
    [
        .. Basic.Reference.Assemblies.Net100.References.All,
        MetadataReference.CreateFromFile(typeof(UnionAttribute).Assembly.Location)
    ];

    private SyntaxTree[]      trees               = null!;
    private SyntaxTree        unrelatedTree       = null!;
    private SyntaxTree        editedUnrelatedTree = null!;
    private SyntaxTree        addedTypeTree       = null!;
    private SyntaxTree        unionTree           = null!;
    private SyntaxTree        editedUnionTree     = null!;
    private CSharpCompilation compilation         = null!;
    private GeneratorDriver   warmDriver          = null!;

    [Params(300)]
    public int Unions { get; set; }

    /// <summary>
    ///     A cold run, like a build. We create a new compilation every time, so no symbols are
    ///     cached from an earlier run.
    /// </summary>
    [Benchmark]
    public GeneratorDriver FirstRun() => CreateDriver().RunGenerators(CreateCompilation());

    /// <summary>
    ///     A run after adding a field to a file that has no unions.
    /// </summary>
    [Benchmark]
    public GeneratorDriver EditUnrelatedFile() =>
        warmDriver.RunGenerators(compilation.ReplaceSyntaxTree(unrelatedTree, editedUnrelatedTree));

    /// <summary>
    ///     A run after adding a class to a file that has no unions, which can change which type a
    ///     name refers to.
    /// </summary>
    [Benchmark]
    public GeneratorDriver AddTypeToUnrelatedFile() =>
        warmDriver.RunGenerators(compilation.ReplaceSyntaxTree(unrelatedTree, addedTypeTree));

    /// <summary>
    ///     A run after editing 1 union's file.
    /// </summary>
    [Benchmark]
    public GeneratorDriver EditUnionFile() =>
        warmDriver.RunGenerators(compilation.ReplaceSyntaxTree(unionTree, editedUnionTree));

    [GlobalSetup]
    public void Setup()
    {
        // Each union looks like a typical command problem: 3 members without state and 2 with.
        var unionTrees = Enumerable.Range(start: 0, count: Unions)
            .Select(i => CSharpSyntaxTree.ParseText(
                text: $$"""
                        using FxKit.CompilerServices;

                        namespace Benchmark.Problems;

                        [Union]
                        public partial record Problem{{i}}
                        {
                            partial record NotFound(System.Guid Id);
                            partial record Denied;
                            partial record RevisionMismatch(long CurrentRevision);
                            partial record NotAllowed;
                            partial record Gone;
                        }
                        """,
                path: $"Problem{i}.cs"));

        unrelatedTree = CSharpSyntaxTree.ParseText(
            text: "public class Unrelated { }",
            path: "Unrelated.cs");
        editedUnrelatedTree = CSharpSyntaxTree.ParseText(
            text: "public class Unrelated { public int Edited; }",
            path: "Unrelated.cs");

        addedTypeTree = CSharpSyntaxTree.ParseText(
            text: "public class Unrelated { } public class Added { }",
            path: "Unrelated.cs");

        var unionTreeArray = unionTrees.ToArray();
        unionTree = unionTreeArray[0];
        editedUnionTree = CSharpSyntaxTree.ParseText(
            text: unionTree.ToString()
                .Replace("partial record Gone;", "partial record Gone; partial record Expired;"),
            path: unionTree.FilePath);

        trees = [.. unionTreeArray, unrelatedTree];
        compilation = CreateCompilation();
        warmDriver = CreateDriver().RunGenerators(compilation);

        // Make sure the generator ran and produced 1 file per union.
        var generated = warmDriver.GetRunResult().GeneratedTrees.Length;
        if (generated != Unions)
        {
            throw new InvalidOperationException($"Expected {Unions} generated files, got {generated}");
        }
    }

    private CSharpCompilation CreateCompilation() =>
        CSharpCompilation.Create(
            "Benchmark",
            trees,
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    private static GeneratorDriver CreateDriver() =>
        CSharpGeneratorDriver.Create(new UnionGenerator());
}
