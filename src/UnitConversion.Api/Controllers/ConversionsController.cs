using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Models;
using UnitConversion.Api.Services;

namespace UnitConversion.Api.Controllers;

[ApiController]
[Route("api/v1/conversions")]
[Produces("application/json")]
public sealed class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;

    public ConversionsController(IConversionService conversionService)
        => _conversionService = conversionService;

    /// <summary>Converts a numeric value from one unit of measurement to another.</summary>
    /// <param name="request">The value and the source/target units.</param>
    /// <response code="200">The conversion succeeded.</response>
    /// <response code="400">The request was invalid, a unit is unknown, or the units are incompatible.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ConvertResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ConvertResponse> Convert([FromBody] ConvertRequest request)
    {
        try
        {
            // Value is validated as required via data annotations, so it is non-null here.
            var result = _conversionService.Convert(request.Value!.Value, request.From, request.To);

            return Ok(new ConvertResponse
            {
                Value = request.Value!.Value,
                From = result.FromUnit.Symbol,
                To = result.ToUnit.Symbol,
                Result = result.Result,
                Category = result.Category,
            });
        }
        catch (ConversionException ex)
        {
            return Problem(
                title: "Conversion failed",
                detail: ex.Message,
                statusCode: StatusCodes.Status400BadRequest,
                type: $"urn:unit-conversion:error:{ex.ErrorType}");
        }
    }
}
