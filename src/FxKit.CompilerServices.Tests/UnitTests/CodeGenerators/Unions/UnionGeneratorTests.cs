using FluentAssertions;
using FxKit.CompilerServices.CodeGenerators.Unions;
using FxKit.CompilerServices.Tests.TestUtils;

namespace FxKit.CompilerServices.Tests.UnitTests.CodeGenerators.Unions;

public class UnionGeneratorTests
{
    [Test]
    public async Task GeneratesUnion()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            [Union]
            public partial record CSharpLanguageIssues
            {
                partial record TerribleLambdaInference;
                partial record NoExhaustiveMatch(List<string> PotentialSolutions);
                partial record NoHigherKindedTypes(List<string> PotentialSolutions, bool CanBeDebated);
                partial record NoDiscriminatedUnions();
            }
            """);
        await output.VerifyGeneratedCode();
    }

    [Test]
    public async Task SupportsGlobalNamespace()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            [Union]
            public partial record UnionInGlobalNamespace
            {
                partial record ItWorks(string Cool);
            }
            """);
        await output.VerifyGeneratedCode();
    }

    [Test]
    public async Task SupportsNestedTypes()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            public partial class One
            {
                [Union]
                public partial record Problem
                {
                    partial record Invalid;
                    partial record Denied;
                }
            }

            public partial class Two
            {
                [Union]
                public partial record Problem
                {
                    partial record Invalid;
                    partial record Denied;
                }
            }
            """);
        await output.VerifyGeneratedCode();
    }

    [Test]
    public async Task SupportsGenerics()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            [Union]
            public partial record Option<T>
            {
                partial record Some(T Value);
                partial record None;
            }
            """);
        await output.VerifyGeneratedCode();
    }

    [Test]
    public async Task SupportsNullableAnnotations()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            [Union]
            public partial record Foo
            {
                partial record Probably(int? Number, string? Text);
                partial record None;
            }
            """);
        await output.VerifyGeneratedCode();
    }

    [Test]
    public async Task SupportsNullableAnnotationsOnGenerics()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            [Union]
            public partial record TerribleOption<T>
            {
                partial record Probably(T? Value);
                partial record None;
            }
            """);
        await output.VerifyGeneratedCode();
    }

    [Test]
    public void DoesNotGenerateWhenConditionsAreNotMet()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            [Union]
            public record MissingPartial
            {
                partial record Oops;
            }

            [Union]
            public sealed record DeclaredAsSealed
            {
                partial record Oops;
            }

            [Union]
            public partial record HasPrimaryCtor(string NotAllowed)
            {
                partial record Oops;
            }

            public record TheBaseType;

            [Union]
            public partial record InheritsFromAnotherType : TheBaseType
            {
                partial record Oops;
            }
            """);
        output.Should().BeEmpty();
    }

    [Test]
    public async Task DoesNotGenerateMatchWhenMemberHasGeneric()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            [Union]
            public partial record WithGeneric
            {
                partial record Ok;
                partial record Nope<T>;
            }
            """);
        await output.VerifyGeneratedCode();
    }

    [Test]
    public void DoesNotThrowOnBadlyFormattedCode()
    {
        var output = Generate(
            """
            using System.Collections.Generic;
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            [Union]
            public record BadFormatting(st
            {
                partial record Oops;
            }
            """);
        output.Should().BeEmpty();
    }

    [Test]
    public async Task SkipsLambdaForMembersWithMoreThan16Parameters()
    {
        const string Source =
            """
            using FxKit.CompilerServices;

            namespace Super.Duper.Unions;

            [Union]
            public partial record Wide
            {
                partial record Sixteen(int A1, int A2, int A3, int A4, int A5, int A6, int A7, int A8, int A9, int A10, int A11, int A12, int A13, int A14, int A15, int A16);

                partial record Seventeen(int A1, int A2, int A3, int A4, int A5, int A6, int A7, int A8, int A9, int A10, int A11, int A12, int A13, int A14, int A15, int A16, int A17);
            }
            """;

        var generated = Generate(Source);
        await generated.VerifyGeneratedCode();
    }

    private static string Generate(string source) =>
        CodeGeneratorTestUtil.GetGeneratedOutput(new UnionGenerator(), source);
}
