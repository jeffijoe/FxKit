using FxKit.CompilerServices;

namespace FxKit.Benchmarks.ParseLineItem;

// A trimmed-down copy of an expense line item and its value objects from a real app. Each
// value object has an FxKit `Parse` that returns a `Validation`, and a plain `TryParse` that
// returns a problem enum, so both parsers do the same checks.

public enum Category
{
    Travel,
    Meals,
    Other
}

/// <summary>
///     The category as it comes in from the API.
/// </summary>
public enum ApiCategory
{
    Unspecified,
    Travel,
    Meals,
    Other
}

public sealed record AddLineItemRequest(
    Guid? Id,
    string? Description,
    ApiCategory? Category,
    decimal? Amount,
    DateOnly? IncurredOn);

[Lambda]
public partial record LineItem(
    LineItemId Id,
    Description Description,
    Category Category,
    Amount Amount,
    DateOnly IncurredOn);

public enum DescriptionProblem
{
    Empty,
    TooLong
}

public enum AmountProblem
{
    NotPositive,
    TooLarge,
    TooPrecise
}

[Union]
public partial record LineItemIdParseProblem
{
    partial record Empty;
}

[Union]
public partial record DescriptionParseProblem
{
    partial record Empty;

    partial record TooLong(int MaxLength);
}

[Union]
public partial record AmountParseProblem
{
    partial record NotPositive;

    partial record TooLarge(decimal Max);

    partial record TooPrecise;
}

public sealed class LineItemId : ValueOf<Guid>
{
    private LineItemId(Guid value)
        : base(value)
    {
    }

    public static Validation<LineItemId, LineItemIdParseProblem> Parse(Guid? value) =>
        value is null || value == Guid.Empty
            ? LineItemIdParseProblem.Empty.Of()
            : new LineItemId(value.Value);

    public static LineItemId? TryParse(Guid? value) =>
        value is null || value == Guid.Empty ? null : new LineItemId(value.Value);
}

public sealed class Description : ValueOf<string>
{
    public const int MaxLength = 500;

    private Description(string value)
        : base(value)
    {
    }

    public static Validation<Description, DescriptionParseProblem> Parse(string? value) =>
        value?.Trim() switch
        {
            null or ""              => DescriptionParseProblem.Empty.Of(),
            { Length: > MaxLength } => DescriptionParseProblem.TooLong.Of(MaxLength),
            var trimmed             => new Description(trimmed)
        };

    public static DescriptionProblem? TryParse(string? value, out Description? description)
    {
        description = null;
        switch (value?.Trim())
        {
            case null or "":
                return DescriptionProblem.Empty;
            case { Length: > MaxLength }:
                return DescriptionProblem.TooLong;
            case var trimmed:
                description = new Description(trimmed);
                return null;
        }
    }
}

public sealed class Amount : ValueOf<decimal>
{
    public const decimal Max = 25_000m;

    private Amount(decimal value)
        : base(value)
    {
    }

    public static Validation<Amount, AmountParseProblem> Parse(decimal amount) =>
        amount switch
        {
            <= 0                                                => AmountParseProblem.NotPositive.Of(),
            > Max                                               => AmountParseProblem.TooLarge.Of(Max),
            _ when decimal.Round(amount, decimals: 2) != amount => AmountParseProblem.TooPrecise.Of(),
            _                                                   => new Amount(amount)
        };

    public static AmountProblem? TryParse(decimal amount, out Amount? parsed)
    {
        parsed = null;
        switch (amount)
        {
            case <= 0:
                return AmountProblem.NotPositive;
            case > Max:
                return AmountProblem.TooLarge;
            case var _ when decimal.Round(amount, decimals: 2) != amount:
                return AmountProblem.TooPrecise;
            default:
                parsed = new Amount(amount);
                return null;
        }
    }
}
