using System.ComponentModel.DataAnnotations;

namespace UnitConversion.Api.Models;

/// <summary>Request body for a conversion.</summary>
public sealed class ConvertRequest
{
    /// <summary>The numeric value to convert.</summary>
    /// <example>100</example>
    [Required]
    public double? Value { get; init; }

    /// <summary>The unit to convert from (symbol, name or alias). E.g. "m", "meter", "metre".</summary>
    /// <example>m</example>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string From { get; init; } = string.Empty;

    /// <summary>The unit to convert to (symbol, name or alias). E.g. "ft", "foot", "feet".</summary>
    /// <example>ft</example>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string To { get; init; } = string.Empty;
}
