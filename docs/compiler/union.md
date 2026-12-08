# Union Generator

Simplifies the construction of discriminated unions using `record`s. It also includes an analyzer to ensure correct
usage.

```csharp
// Makes `BoxedValue` abstract
[Union]
public partial record BoxedValue
{
    // Each entry becomes `public sealed partial record`
    partial record StringValue(string Value);
    partial record IntValue(int Value);
}
```

This grants `BoxedValue` some new powers.

* `BoxedValue.[Member].Of`: A static function alias for the constructor that returns the base type.
  Useful for inference.
  ```csharp
  // Does not compile
  var value = true ? new BoxedValue.StringValue("One") : new BoxedValue.IntValue(2);

  // Compiles
  var value = true ? BoxedValue.StringValue.Of("One") : BoxedValue.IntValue.Of(2);
  ```
* `BoxedValue.[Member].λ`: A `Func` version of the above, for members with up to 16 parameters, see
  [the `[Lambda]` generator](/compiler/lambda).
* `BoxedValue.Match`: A function for exhaustive matching on the union's members,
  see [the `[EnumMatch]` generator](/compiler/enum-match).
  ```csharp
  var matched = value.Match(
    StringValue: sv => $"string:{sv.Value}",
    IntValue: iv => $"int:{iv.Value}");
  ```

## Member parameters

A member's data has to come from a primary constructor, declared on the member inside the `[Union]` declaration. The
generator only reads that parameter list, because looking up a member's constructors through Roslyn is slow, and the
generator runs again whenever a declaration changes.

```csharp
[Union]
public partial record Problem
{
    // Good: the parameters are part of the union's declaration.
    partial record Invalid(string Reason);

    // Not supported: the analyzer reports FXKIT0011.
    partial record Conflict
    {
        public Conflict(int version) { }
    }

    partial record NotFound;
}

public partial record Problem
{
    // Not supported: the generator doesn't see parameters declared in another partial declaration.
    partial record NotFound(string Id);
}
```

The analyzer only checks the `[Union]` declaration itself, so it doesn't catch the last case. You can still add
properties and methods to a member in another partial declaration.