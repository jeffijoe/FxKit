using BenchmarkDotNet.Attributes;

namespace FxKit.Benchmarks.ParseLineItem;

public enum ParseScenario
{
    /// <summary>
    ///     Every field is valid.
    /// </summary>
    Valid,

    /// <summary>
    ///     3 of the 5 fields are invalid, so 3 errors are collected.
    /// </summary>
    ThreeInvalid
}

/// <summary>
///     Compares parsing an API request with the <c>Validation</c> applicative and with plain code.
/// </summary>
[MemoryDiagnoser]
public class ParseLineItemBenchmarks
{
    private AddLineItemRequest request = null!;

    [Params(ParseScenario.Valid, ParseScenario.ThreeInvalid)]
    public ParseScenario Scenario { get; set; }

    // Both benchmarks also build the Bad Request message from the errors, like an API handler
    // does, because FxKit collects the errors lazily and only pays for them when they're read.

    [Benchmark(Baseline = true)]
    public string Plain() =>
        PlainLineItemParser.Parse(request) is { Errors: { } errors }
            ? ToBadRequestMessage(errors)
            : "";

    [Benchmark]
    public string FxKitApplicative() =>
        FxKitLineItemParser.Parse(request)
            .Match(Valid: static _ => "", Invalid: static e => ToBadRequestMessage(e.ToList()));

    [Benchmark]
    public string FxKitApplyAll() =>
        FxKitLineItemParser.ParseAll(request)
            .Match(Valid: static _ => "", Invalid: static e => ToBadRequestMessage(e.ToList()));

    [GlobalSetup]
    public void Setup()
    {
        request = Scenario switch
        {
            ParseScenario.Valid => new AddLineItemRequest(
                Id: Guid.NewGuid(),
                Description: "  Taxi from the airport ",
                Category: ApiCategory.Travel,
                Amount: 42.50m,
                IncurredOn: new DateOnly(year: 2026, month: 11, day: 2)),
            _ => new AddLineItemRequest(
                Id: Guid.NewGuid(),
                Description: "   ",
                Category: ApiCategory.Unspecified,
                Amount: 42.555m,
                IncurredOn: new DateOnly(year: 2026, month: 11, day: 2))
        };

        // Make sure both parsers agree before we time them.
        var plain = Plain();
        var fxKit = FxKitApplicative();
        var applyAll = FxKitApplyAll();
        var expectValid = Scenario == ParseScenario.Valid;
        if (plain != fxKit || plain != applyAll || plain == "" != expectValid)
        {
            throw new InvalidOperationException(
                $"Parsers disagree for {Scenario}: plain='{plain}', fxKit='{fxKit}', applyAll='{applyAll}'");
        }
    }

    // Same as the real app's `ToBadRequestFromValidationErrors`.
    private static string ToBadRequestMessage(IReadOnlyList<string> errors) =>
        string.Join(separator: ". ", errors);
}
