namespace UnitConversion.Api.Domain;

/// <summary>
/// The built-in, hardcoded catalog of supported units.
/// </summary>
/// <remarks>
/// <para>
/// Each category declares a base unit (the one with factor <c>1</c>) and expresses
/// every other unit relative to it. Linear units use <see cref="Unit.Linear"/>;
/// temperature is affine and supplies explicit to/from-base functions.
/// </para>
/// <para>
/// Adding a unit is a one-line change here; adding a whole category is a new entry in
/// <see cref="BuildCategories"/>. When the catalog needs to scale to hundreds of units,
/// this class can be replaced by a data-driven implementation behind the same
/// <see cref="IUnitCatalog"/> interface.
/// </para>
/// </remarks>
public sealed class InMemoryUnitCatalog : IUnitCatalog
{
    private readonly IReadOnlyList<UnitCategory> _categories;
    private readonly IReadOnlyDictionary<string, UnitCategory> _categoriesByName;

    public InMemoryUnitCatalog()
    {
        _categories = BuildCategories();
        _categoriesByName = _categories.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<UnitCategory> Categories => _categories;

    public bool TryGetCategory(string name, out UnitCategory category)
        => _categoriesByName.TryGetValue(name, out category!);

    public bool TryFindCategoryForUnit(string unitKey, out UnitCategory category, out Unit unit)
    {
        foreach (var candidate in _categories)
        {
            if (candidate.TryGetUnit(unitKey, out var foundUnit))
            {
                category = candidate;
                unit = foundUnit;
                return true;
            }
        }

        category = null!;
        unit = null!;
        return false;
    }

    private static IReadOnlyList<UnitCategory> BuildCategories() =>
    [
        BuildLength(),
        BuildMass(),
        BuildTemperature(),
    ];

    // Base unit: meter.
    private static UnitCategory BuildLength() => new("length",
    [
        Unit.Linear("Meter", "m", 1.0, aliases: ["metre", "meters", "metres"]),
        Unit.Linear("Kilometer", "km", 1_000.0, aliases: ["kilometre", "kilometers", "kilometres"]),
        Unit.Linear("Centimeter", "cm", 0.01, aliases: ["centimetre", "centimeters"]),
        Unit.Linear("Millimeter", "mm", 0.001, aliases: ["millimetre", "millimeters"]),
        Unit.Linear("Mile", "mi", 1_609.344, aliases: ["miles"]),
        Unit.Linear("Yard", "yd", 0.9144, aliases: ["yards"]),
        Unit.Linear("Foot", "ft", 0.3048, aliases: ["feet"]),
        Unit.Linear("Inch", "in", 0.0254, aliases: ["inches"]),
    ]);

    // Base unit: kilogram.
    private static UnitCategory BuildMass() => new("mass",
    [
        Unit.Linear("Kilogram", "kg", 1.0, aliases: ["kilograms", "kilo", "kilos"]),
        Unit.Linear("Gram", "g", 0.001, aliases: ["grams"]),
        Unit.Linear("Milligram", "mg", 0.000_001, aliases: ["milligrams"]),
        Unit.Linear("Tonne", "t", 1_000.0, aliases: ["tonnes", "metric ton"]),
        Unit.Linear("Pound", "lb", 0.453_592_37, aliases: ["lbs", "pounds"]),
        Unit.Linear("Ounce", "oz", 0.028_349_523_125, aliases: ["ounces"]),
        Unit.Linear("Stone", "st", 6.350_293_18, aliases: ["stones"]),
    ]);

    // Base unit: Kelvin. Temperature conversions are affine, so each unit supplies
    // explicit to/from-base functions instead of a single multiplication factor.
    private static UnitCategory BuildTemperature() => new("temperature",
    [
        new Unit("Kelvin", "K", toBase: k => k, fromBase: k => k, aliases: ["kelvins"]),
        new Unit("Celsius", "C",
            toBase: c => c + 273.15,
            fromBase: k => k - 273.15,
            aliases: ["°C", "centigrade"]),
        new Unit("Fahrenheit", "F",
            toBase: f => (f - 32.0) * 5.0 / 9.0 + 273.15,
            fromBase: k => (k - 273.15) * 9.0 / 5.0 + 32.0,
            aliases: ["°F"]),
    ]);
}
