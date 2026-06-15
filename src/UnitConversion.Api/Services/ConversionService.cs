using UnitConversion.Api.Domain;

namespace UnitConversion.Api.Services;

/// <summary>
/// Default <see cref="IConversionService"/> that converts via each category's base unit:
/// the source value is first expressed in the base unit, then re-expressed in the target unit.
/// </summary>
public sealed class ConversionService : IConversionService
{
    private readonly IUnitCatalog _catalog;

    public ConversionService(IUnitCatalog catalog) => _catalog = catalog;

    public ConversionResult Convert(double value, string fromUnit, string toUnit)
    {
        if (!_catalog.TryFindCategoryForUnit(fromUnit, out var fromCategory, out var from))
        {
            throw new ConversionException(
                ConversionErrorType.UnknownFromUnit,
                $"Unknown source unit '{fromUnit}'.");
        }

        if (!_catalog.TryFindCategoryForUnit(toUnit, out var toCategory, out var to))
        {
            throw new ConversionException(
                ConversionErrorType.UnknownToUnit,
                $"Unknown target unit '{toUnit}'.");
        }

        if (!string.Equals(fromCategory.Name, toCategory.Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new ConversionException(
                ConversionErrorType.IncompatibleUnits,
                $"Cannot convert from '{from.Name}' ({fromCategory.Name}) to " +
                $"'{to.Name}' ({toCategory.Name}): units belong to different categories.");
        }

        var inBaseUnit = from.ToBase(value);
        var result = to.FromBase(inBaseUnit);

        return new ConversionResult(fromCategory.Name, from, to, result);
    }
}
