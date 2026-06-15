namespace UnitConversion.Api.Domain;

/// <summary>
/// Provides access to the set of supported unit categories.
/// </summary>
/// <remarks>
/// This abstraction is the seam that keeps the rest of the application unaware of
/// <em>where</em> units come from. Today they are hardcoded (see
/// <see cref="InMemoryUnitCatalog"/>); a future implementation could load them from
/// a database or configuration without touching the conversion logic or controllers.
/// </remarks>
public interface IUnitCatalog
{
    /// <summary>All known categories.</summary>
    IReadOnlyCollection<UnitCategory> Categories { get; }

    /// <summary>Attempts to resolve a category by name (case-insensitive).</summary>
    bool TryGetCategory(string name, out UnitCategory category);

    /// <summary>
    /// Finds the category that owns the given unit key (symbol, name or alias).
    /// Returns <c>false</c> if no category contains a matching unit.
    /// </summary>
    bool TryFindCategoryForUnit(string unitKey, out UnitCategory category, out Unit unit);
}
