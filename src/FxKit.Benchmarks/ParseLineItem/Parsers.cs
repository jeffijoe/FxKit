namespace FxKit.Benchmarks.ParseLineItem;

/// <summary>
///     Parses a request with the <c>Validation</c> applicative, the way the real parser is written.
/// </summary>
public static class FxKitLineItemParser
{
    public static Validation<LineItem, string> Parse(AddLineItemRequest body) =>
        Valid(LineItem.λ)
            .Apply(ParseLineItemId(body.Id))
            .Apply(
                Description.Parse(body.Description)
                    .MapInvalid(p => p.Match(
                        Empty: _ => "The description cannot be empty",
                        TooLong: tooLong =>
                            $"The description cannot be longer than {tooLong.MaxLength} characters")))
            .Apply(ParseCategory(body.Category))
            .Apply(
                Required(body.Amount, "amount")
                    .FlatMap(amount => Amount.Parse(amount)
                        .MapInvalid(p => p.Match(
                            NotPositive: _ => "The amount must be greater than zero",
                            TooLarge: tooLarge => $"A single expense cannot be more than {tooLarge.Max}",
                            TooPrecise: _ => "The amount cannot have more than 2 decimal places"))))
            .Apply(Required(body.IncurredOn, "incurred_on"));

    /// <summary>
    ///     Same as <see cref="Parse" />, but applies all 5 arguments at once.
    /// </summary>
    public static Validation<LineItem, string> ParseAll(AddLineItemRequest body) =>
        Valid(LineItem.λ)
            .Apply(
                ParseLineItemId(body.Id),
                Description.Parse(body.Description)
                    .MapInvalid(p => p.Match(
                        Empty: _ => "The description cannot be empty",
                        TooLong: tooLong =>
                            $"The description cannot be longer than {tooLong.MaxLength} characters")),
                ParseCategory(body.Category),
                Required(body.Amount, "amount")
                    .FlatMap(amount => Amount.Parse(amount)
                        .MapInvalid(p => p.Match(
                            NotPositive: _ => "The amount must be greater than zero",
                            TooLarge: tooLarge => $"A single expense cannot be more than {tooLarge.Max}",
                            TooPrecise: _ => "The amount cannot have more than 2 decimal places"))),
                Required(body.IncurredOn, "incurred_on"));

    private static Validation<LineItemId, string> ParseLineItemId(Guid? id) =>
        LineItemId.Parse(id)
            .MapInvalid(p => p.Match(Empty: _ => "The line item ID cannot be empty"));

    private static Validation<Category, string> ParseCategory(ApiCategory? category) =>
        category switch
        {
            null or ApiCategory.Unspecified => "The category is required",
            ApiCategory.Travel              => Category.Travel,
            ApiCategory.Meals               => Category.Meals,
            ApiCategory.Other               => Category.Other,
            _                               => $"Unknown category '{category}'"
        };

    private static Validation<T, string> Required<T>(T? value, string field)
        where T : struct =>
        value.HasValue ? value.Value : $"The {field} is required";
}

/// <summary>
///     The outcome of the plain parser. Exactly one of the two is set.
/// </summary>
public readonly record struct PlainParseOutcome(LineItem? LineItem, IReadOnlyList<string>? Errors);

/// <summary>
///     Parses a request with if statements, collecting errors in a list.
/// </summary>
public static class PlainLineItemParser
{
    public static PlainParseOutcome Parse(AddLineItemRequest body)
    {
        // We only create the list when there's an error, like hand-written code usually does.
        List<string>? errors = null;

        var id = LineItemId.TryParse(body.Id);
        if (id is null)
        {
            (errors ??= []).Add("The line item ID cannot be empty");
        }

        var descriptionProblem = Description.TryParse(body.Description, out var description);
        if (descriptionProblem is not null)
        {
            (errors ??= []).Add(
                descriptionProblem == DescriptionProblem.Empty
                    ? "The description cannot be empty"
                    : $"The description cannot be longer than {Description.MaxLength} characters");
        }

        var category = ParseCategory(body.Category, ref errors);

        Amount? amount = null;
        if (body.Amount is null)
        {
            (errors ??= []).Add("The amount is required");
        }
        else if (Amount.TryParse(body.Amount.Value, out amount) is { } amountProblem)
        {
            (errors ??= []).Add(
                amountProblem switch
                {
                    AmountProblem.NotPositive => "The amount must be greater than zero",
                    AmountProblem.TooLarge    => $"A single expense cannot be more than {Amount.Max}",
                    _                         => "The amount cannot have more than 2 decimal places"
                });
        }

        if (body.IncurredOn is null)
        {
            (errors ??= []).Add("The incurred_on is required");
        }

        if (errors is not null)
        {
            return new PlainParseOutcome(LineItem: null, Errors: errors);
        }

        return new PlainParseOutcome(
            LineItem: new LineItem(id!, description!, category!.Value, amount!, body.IncurredOn!.Value),
            Errors: null);
    }

    private static Category? ParseCategory(ApiCategory? category, ref List<string>? errors)
    {
        switch (category)
        {
            case ApiCategory.Travel:
                return Category.Travel;
            case ApiCategory.Meals:
                return Category.Meals;
            case ApiCategory.Other:
                return Category.Other;
            case null or ApiCategory.Unspecified:
                (errors ??= []).Add("The category is required");
                return null;
            default:
                (errors ??= []).Add($"Unknown category '{category}'");
                return null;
        }
    }
}
