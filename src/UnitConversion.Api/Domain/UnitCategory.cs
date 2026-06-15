namespace UnitConversion.Api.Domain;

/// <summary>
/// A group of units that measure the same physical quantity (e.g. length) and
/// can therefore be converted between one another via a shared base unit.
/// </summary>
public sealed class UnitCategory
{
    private readonly IReadOnlyList<Unit> _units;
    private readonly IReadOnlyDictionary<string, Unit> _unitsByKey;

    public UnitCategory(string name, IReadOnlyList<Unit> units)
    {
        if (units.Count == 0)
        {
            throw new ArgumentException($"Category '{name}' must contain at least one unit.", nameof(units));
        }

        Name = name;
        _units = units;

        // Build a case-insensitive lookup keyed by symbol, name and any aliases so
        // callers can reference a unit in whichever way is most natural to them.
        var byKey = new Dictionary<string, Unit>(StringComparer.OrdinalIgnoreCase);
        foreach (var unit in units)
        {
            AddKey(byKey, unit.Symbol, unit, name);
            AddKey(byKey, unit.Name, unit, name);
            foreach (var alias in unit.Aliases)
            {
                AddKey(byKey, alias, unit, name);
            }
        }

        _unitsByKey = byKey;
    }

    /// <summary>The category name, e.g. "length", "temperature", "mass".</summary>
    public string Name { get; }

    /// <summary>All units belonging to this category.</summary>
    public IReadOnlyList<Unit> Units => _units;

    /// <summary>Attempts to resolve a unit by symbol, name or alias (case-insensitive).</summary>
    public bool TryGetUnit(string key, out Unit unit) => _unitsByKey.TryGetValue(key, out unit!);

    private static void AddKey(IDictionary<string, Unit> map, string key, Unit unit, string categoryName)
    {
        // A key repeating for the same unit (e.g. an alias equal to its name) is harmless
        // and ignored. A key that resolves to a *different* unit is a genuine ambiguity.
        if (map.TryGetValue(key, out var existing))
        {
            if (!ReferenceEquals(existing, unit))
            {
                throw new ArgumentException(
                    $"Ambiguous unit key '{key}' in category '{categoryName}': " +
                    $"maps to both '{existing.Name}' and '{unit.Name}'.");
            }

            return;
        }

        map[key] = unit;
    }
}
