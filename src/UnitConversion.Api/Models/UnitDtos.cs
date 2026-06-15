namespace UnitConversion.Api.Models;

/// <summary>Describes a single unit for discovery endpoints.</summary>
public sealed class UnitDto
{
    public required string Name { get; init; }
    public required string Symbol { get; init; }
    public required IReadOnlyCollection<string> Aliases { get; init; }
}

/// <summary>Describes a category and the units it contains.</summary>
public sealed class CategoryDto
{
    public required string Name { get; init; }
    public required IReadOnlyCollection<UnitDto> Units { get; init; }
}
