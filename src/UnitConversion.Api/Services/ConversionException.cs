namespace UnitConversion.Api.Services;

/// <summary>
/// Identifies why a conversion request could not be satisfied. Maps cleanly onto
/// HTTP problem responses at the API boundary.
/// </summary>
public enum ConversionErrorType
{
    /// <summary>The "from" unit was not recognised.</summary>
    UnknownFromUnit,

    /// <summary>The "to" unit was not recognised.</summary>
    UnknownToUnit,

    /// <summary>Both units are known but belong to different categories (e.g. meter to kilogram).</summary>
    IncompatibleUnits,
}

/// <summary>
/// Thrown when a conversion cannot be performed due to invalid or incompatible units.
/// </summary>
public sealed class ConversionException : Exception
{
    public ConversionException(ConversionErrorType errorType, string message) : base(message)
    {
        ErrorType = errorType;
    }

    public ConversionErrorType ErrorType { get; }
}
