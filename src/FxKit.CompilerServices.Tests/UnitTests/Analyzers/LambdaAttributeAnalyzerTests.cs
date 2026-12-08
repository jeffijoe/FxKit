using FluentAssertions;
using FxKit.CompilerServices.Analyzers;
using FxKit.CompilerServices.Tests.TestUtils;
using Microsoft.CodeAnalysis;

namespace FxKit.CompilerServices.Tests.UnitTests.Analyzers;

public class LambdaAttributeAnalyzerTests
{
    [Test]
    public async Task DoesNotReportWhenUsedCorrectly()
    {
        const string Source = @"
using FxKit.CompilerServices;

namespace Super.Duper.Lambdas;

public partial class MyClass
{
    [Lambda]
    public static int DefinitelyStatic(int arg) => arg;
}

[Lambda]
public partial record MyRecord(int MyParameter);

[Lambda]
public partial class MyClassWithPrimaryCtor(int MyParameter);

[Lambda]
public partial record Sixteen(int A1, int A2, int A3, int A4, int A5, int A6, int A7, int A8, int A9, int A10, int A11, int A12, int A13, int A14, int A15, int A16);
";
        var diagnostics = await Analyze(Source);
        diagnostics.Should().BeEmpty();
    }

    [Test]
    public async Task ReportsWhenMissingStaticOnMethod()
    {
        const string Source = @"
using FxKit.CompilerServices;

namespace Super.Duper.Lambdas;

public partial class MyClass
{
    [Lambda]
    public int NotStatic(int arg) => arg;
}
";
        var diagnostics = await Analyze(Source);
        await diagnostics.VerifyDiagnostics();
    }

    [Test]
    public async Task ReportsWhenThereAreMoreThan16Parameters()
    {
        const string Source = @"
using FxKit.CompilerServices;

namespace Super.Duper.Lambdas;

[Lambda]
public partial record Seventeen(int A1, int A2, int A3, int A4, int A5, int A6, int A7, int A8, int A9, int A10, int A11, int A12, int A13, int A14, int A15, int A16, int A17);

public partial class MyClass
{
    [Lambda]
    public static int SeventeenArgs(int A1, int A2, int A3, int A4, int A5, int A6, int A7, int A8, int A9, int A10, int A11, int A12, int A13, int A14, int A15, int A16, int A17) => A1;
}
";
        var diagnostics = await Analyze(Source);
        await diagnostics.VerifyDiagnostics();
    }

    private static Task<IReadOnlyList<Diagnostic>> Analyze(string source) =>
        AnalyzerTestUtil.GetDiagnosticsAsync(new LambdaAttributeAnalyzer(), source);
}
