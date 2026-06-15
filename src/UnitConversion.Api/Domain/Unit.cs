namespace UnitConversion.Api.Domain;

/// <summary>
/// Represents a single unit of measurement within a <see cref="UnitCategory"/>.
/// </summary>
/// <remarks>
/// Conversions are expressed relative to the category's base unit through the
/// <see cref="ToBase"/> and <see cref="FromBase"/> functions. Modelling the
/// conversion as a pair of functions (rather than a single multiplication factor)
/// lets the same mechanism describe both linear conversions (e.g. metres, feet)
/// and affine ones that need an offset (e.g. Celsius, Fahrenheit).
/// </remarks>
public sealed class Unit
{
    public Unit(
        string name,
        string symbol,
        Func<double, double> toBase,
        Func<double, double> fromBase,
        IReadOnlyCollection<string>? aliases = null)
    {
        Name = name;
        Symbol = symbol;
        ToBase = toBase;
        FromBase = fromBase;
        Aliases = aliases ?? Array.Empty<string>();
    }

    /// <summary>Human-readable name, e.g. "Meter".</summary>
    public string Name { get; }

    /// <summary>Short symbol, e.g. "m". Also usable as a lookup key.</summary>
    public string Symbol { get; }

    /// <summary>Additional names callers may use to reference this unit, e.g. "metre", "metres".</summary>
    public IReadOnlyCollection<string> Aliases { get; }

    /// <summary>Converts a value expressed in this unit into the category's base unit.</summary>
    public Func<double, double> ToBase { get; }

    /// <summary>Converts a value expressed in the category's base unit into this unit.</summary>
    public Func<double, double> FromBase { get; }

    /// <summary>
    /// Creates a unit whose conversion to the base unit is a simple multiplication,
    /// i.e. <c>1 unit = factor base-units</c>. Suitable for length, mass, volume, etc.
    /// </summary>
    public static Unit Linear(
        string name,
        string symbol,
        double factor,
        IReadOnlyCollection<string>? aliases = null)
        => new(name, symbol, value => value * factor, value => value / factor, aliases);
}
