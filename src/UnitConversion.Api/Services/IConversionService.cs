using UnitConversion.Api.Domain;

namespace UnitConversion.Api.Services;

/// <summary>Result of a successful conversion.</summary>
/// <param name="Category">The category the conversion took place in (e.g. "length").</param>
/// <param name="FromUnit">The resolved source unit.</param>
/// <param name="ToUnit">The resolved target unit.</param>
/// <param name="Result">The converted value.</param>
public readonly record struct ConversionResult(
    string Category,
    Unit FromUnit,
    Unit ToUnit,
    double Result);

/// <summary>Performs conversions between units of measurement.</summary>
public interface IConversionService
{
    /// <summary>
    /// Converts <paramref name="value"/> from one unit to another. Units are resolved
    /// by symbol, name or alias (case-insensitive).
    /// </summary>
    /// <exception cref="ConversionException">
    /// Thrown when a unit is unknown or the two units are not compatible.
    /// </exception>
    ConversionResult Convert(double value, string fromUnit, string toUnit);
}
