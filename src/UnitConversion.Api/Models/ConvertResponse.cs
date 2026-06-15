namespace UnitConversion.Api.Models;

/// <summary>Result of a successful conversion.</summary>
public sealed class ConvertResponse
{
    /// <summary>The original value that was supplied.</summary>
    /// <example>100</example>
    public required double Value { get; init; }

    /// <summary>The canonical symbol of the resolved source unit.</summary>
    /// <example>m</example>
    public required string From { get; init; }

    /// <summary>The canonical symbol of the resolved target unit.</summary>
    /// <example>ft</example>
    public required string To { get; init; }

    /// <summary>The converted value.</summary>
    /// <example>328.0839895013123</example>
    public required double Result { get; init; }

    /// <summary>The measurement category the conversion took place in.</summary>
    /// <example>length</example>
    public required string Category { get; init; }
}
