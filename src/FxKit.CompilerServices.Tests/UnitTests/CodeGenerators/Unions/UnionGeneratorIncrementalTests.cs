using FluentAssertions;
using FxKit.CompilerServices.CodeGenerators.Unions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace FxKit.CompilerServices.Tests.UnitTests.CodeGenerators.Unions;

public class UnionGeneratorIncrementalTests
{
    private const string UnionWithAmount =
        """
        using FxKit.CompilerServices;
        using Money;

        namespace App;

        [Union]
        public partial record Problem
        {
            partial record Over(Amount Limit);
            partial record Denied;
        }
        """;

    private const string MoneyAmount =
        """
        namespace Money;

        public class Amount;
        """;

    private const string Unrelated =
        """
        namespace Other;

        class X
        {
            void M() { }
        }
        """;

    private const string UnionWithoutUsing =
        """
        namespace App;

        [Union]
        public partial record Problem
        {
            partial record Denied;
        }
        """;

    private static readonly MetadataReference[] BaseReferences =
    [
        .. Basic.Reference.Assemblies.Net100.References.All,
        MetadataReference.CreateFromFile(typeof(UnionAttribute).Assembly.Location)
    ];

    [TestCaseSource(nameof(Edits))]
    public void IncrementalRunMatchesAFreshRun(string[] before, string[] after)
    {
        var beforeCompilation = CreateCompilation(before);
        var afterCompilation = ReplaceTrees(beforeCompilation, after);

        var initial = CreateDriver().RunGenerators(beforeCompilation);
        var edited = initial.RunGenerators(afterCompilation);
        var fresh = CreateDriver().RunGenerators(afterCompilation);

        Generated(edited).Should().Equal(Generated(fresh));
    }

    [Test]
    public void ANewReferenceBindsAParameterType()
    {
        const string union =
            """
            using FxKit.CompilerServices;
            using Lib;

            namespace App;

            [Union]
            public partial record Problem
            {
                partial record Over(Amount Limit);
            }
            """;

        var library = CSharpCompilation.Create(
                "Lib",
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace Lib;

                        public class Amount;
                        """)
                ],
                BaseReferences,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .ToMetadataReference();

        var beforeCompilation = CreateCompilation([union]);
        var afterCompilation = beforeCompilation.AddReferences(library);

        var initial = CreateDriver().RunGenerators(beforeCompilation);
        var edited = initial.RunGenerators(afterCompilation);
        var fresh = CreateDriver().RunGenerators(afterCompilation);

        Generated(edited).Should().Equal(Generated(fresh));
        Generated(edited).Should().NotEqual(Generated(initial));
    }

    [Test]
    public void EditingAMethodBodyElsewhereDoesNotRunTheTransform()
    {
        var beforeCompilation = CreateCompilation([UnionWithAmount, MoneyAmount, Unrelated]);
        var afterCompilation = ReplaceTrees(
            beforeCompilation,
            [
                UnionWithAmount,
                MoneyAmount,
                """
                namespace Other;

                class X
                {
                    void M()
                    {
                        var y = 1;
                    }
                }
                """
            ]);

        var initial = CreateDriver().RunGenerators(beforeCompilation);
        var edited = initial.RunGenerators(afterCompilation);

        var steps = edited.GetRunResult().Results.Single().TrackedSteps["UnionTransform"];
        steps.SelectMany(s => s.Outputs)
            .Should()
            .AllSatisfy(o => o.Reason.Should().Be(IncrementalStepRunReason.Cached));
    }

    [Test]
    public void AddingATypeElsewhereRunsTheTransformAgain()
    {
        var beforeCompilation = CreateCompilation([UnionWithAmount, MoneyAmount, Unrelated]);
        var afterCompilation = ReplaceTrees(
            beforeCompilation,
            [
                UnionWithAmount,
                MoneyAmount,
                """
                namespace Other;

                class X
                {
                    void M() { }
                }

                class Y;
                """
            ]);

        var initial = CreateDriver().RunGenerators(beforeCompilation);
        var edited = initial.RunGenerators(afterCompilation);

        var steps = edited.GetRunResult().Results.Single().TrackedSteps["UnionTransform"];
        steps.SelectMany(s => s.Outputs)
            .Should()
            .Contain(o => o.Reason == IncrementalStepRunReason.Unchanged);
    }

    public static IEnumerable<TestCaseData> Edits()
    {
        const string appAmount =
            """
            namespace App;

            public class Amount;
            """;

        yield return Case(
            "A type in the union's namespace shadows an imported one",
            before: [UnionWithAmount, MoneyAmount, Unrelated],
            after: [UnionWithAmount, MoneyAmount, appAmount]);

        yield return Case(
            "The shadowing type is removed",
            before: [UnionWithAmount, MoneyAmount, appAmount],
            after: [UnionWithAmount, MoneyAmount]);

        yield return Case(
            "A global using brings the attribute into scope",
            before: [UnionWithoutUsing, Unrelated],
            after: [UnionWithoutUsing, "global using FxKit.CompilerServices;"]);

        yield return Case(
            "A global alias points the attribute name elsewhere",
            before: [UnionWithoutUsing, "global using Union = FxKit.CompilerServices.UnionAttribute;"],
            after: [UnionWithoutUsing, "global using Union = System.ObsoleteAttribute;"]);

        yield return Case(
            "Another partial declaration gives a member a field",
            before:
            [
                UnionWithAmount,
                MoneyAmount,
                """
                namespace App;

                public partial record Problem
                {
                    public partial record Denied
                    {
                        public static int X = 1;
                    }
                }
                """
            ],
            after:
            [
                UnionWithAmount,
                MoneyAmount,
                """
                namespace App;

                public partial record Problem
                {
                    public partial record Denied
                    {
                        public int X;
                    }
                }
                """
            ]);

        yield return Case(
            "Another partial declaration starts using the field keyword",
            before:
            [
                UnionWithAmount,
                MoneyAmount,
                """
                namespace App;

                public partial record Problem
                {
                    public partial record Denied
                    {
                        public string Name { get => "x"; }
                    }
                }
                """
            ],
            after:
            [
                UnionWithAmount,
                MoneyAmount,
                """
                namespace App;

                public partial record Problem
                {
                    public partial record Denied
                    {
                        public string Name { get => field ??= "x"; }
                    }
                }
                """
            ]);

        const string unionWithoutAccessibility =
            """
            using FxKit.CompilerServices;

            namespace App;

            [Union]
            partial record Problem
            {
                partial record Denied;
            }
            """;

        yield return Case(
            "Another partial declaration sets the accessibility",
            before:
            [
                unionWithoutAccessibility,
                """
                namespace App;

                partial record Problem;
                """
            ],
            after:
            [
                unionWithoutAccessibility,
                """
                namespace App;

                public partial record Problem;
                """
            ]);

        const string nestedUnion =
            """
            using FxKit.CompilerServices;
            using Money;

            namespace App;

            public partial class Outer : Base
            {
                [Union]
                public partial record Problem
                {
                    partial record Over(Amount Limit);
                }
            }
            """;

        yield return Case(
            "A base class of the containing type gets a nested type",
            before:
            [
                nestedUnion,
                MoneyAmount,
                """
                namespace App;

                public class Base;
                """
            ],
            after:
            [
                nestedUnion,
                MoneyAmount,
                """
                namespace App;

                public class Base
                {
                    public class Amount;
                }
                """
            ]);

        const string unionWithTwoImports =
            """
            using FxKit.CompilerServices;
            using Mine;

            namespace App;

            [Union]
            public partial record Problem
            {
                partial record Denied;
            }
            """;

        yield return Case(
            "A second UnionAttribute makes the attribute ambiguous",
            before: [unionWithTwoImports, "namespace Mine;"],
            after:
            [
                unionWithTwoImports,
                """
                namespace Mine;

                public class UnionAttribute : System.Attribute;
                """
            ]);

        yield return Case(
            "The union's own file changes",
            before: [UnionWithAmount, MoneyAmount],
            after:
            [
                UnionWithAmount.Replace(
                    "partial record Denied;",
                    "partial record Denied;\n    partial record Gone;"),
                MoneyAmount
            ]);

        const string unionWithProgram =
            """
            using FxKit.CompilerServices;

            namespace App;

            [Union]
            public partial record Problem
            {
                partial record Over(Program P);
            }
            """;

        yield return Case(
            "Top-level statements declare Program",
            before:
            [
                unionWithProgram,
                """
                namespace App;

                public class Program;
                """
            ],
            after: [unionWithProgram, "System.Console.WriteLine();"]);

        static TestCaseData Case(string name, string[] before, string[] after) =>
            new TestCaseData(before, after).SetName(name);
    }

    private static CSharpCompilation CreateCompilation(string[] sources) =>
        CSharpCompilation.Create(
            "App",
            sources.Select((s, i) => CSharpSyntaxTree.ParseText(s, path: $"File{i}.cs")),
            BaseReferences,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    /// <summary>
    ///     Keeps the trees whose text didn't change, like the IDE does, and replaces the rest.
    /// </summary>
    private static CSharpCompilation ReplaceTrees(CSharpCompilation compilation, string[] sources)
    {
        var oldTrees = compilation.SyntaxTrees.ToArray();
        var result = compilation;
        for (var i = 0; i < Math.Max(oldTrees.Length, sources.Length); i++)
        {
            if (i >= sources.Length)
            {
                result = result.RemoveSyntaxTrees(oldTrees[i]);
            }
            else if (i >= oldTrees.Length)
            {
                result = result.AddSyntaxTrees(
                    CSharpSyntaxTree.ParseText(sources[i], path: $"File{i}.cs"));
            }
            else if (oldTrees[i].ToString() != sources[i])
            {
                result = result.ReplaceSyntaxTree(
                    oldTrees[i],
                    CSharpSyntaxTree.ParseText(sources[i], path: $"File{i}.cs"));
            }
        }

        return result;
    }

    private static GeneratorDriver CreateDriver() =>
        CSharpGeneratorDriver.Create(
            generators: [new UnionGenerator().AsSourceGenerator()],
            driverOptions: new GeneratorDriverOptions(
                disabledOutputs: default,
                trackIncrementalGeneratorSteps: true));

    private static IReadOnlyDictionary<string, string> Generated(GeneratorDriver driver) =>
        driver.GetRunResult()
            .Results.Single()
            .GeneratedSources
            .ToDictionary(s => s.HintName, s => s.SourceText.ToString());
}
