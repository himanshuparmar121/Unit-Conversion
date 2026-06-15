using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Domain;
using UnitConversion.Api.Models;

namespace UnitConversion.Api.Controllers;

[ApiController]
[Route("api/v1/units")]
[Produces("application/json")]
public sealed class UnitsController : ControllerBase
{
    private readonly IUnitCatalog _catalog;

    public UnitsController(IUnitCatalog catalog) => _catalog = catalog;

    /// <summary>Lists every supported category and the units it contains.</summary>
    /// <remarks>Useful for discovering valid values for the conversion endpoint.</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<CategoryDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<CategoryDto>> GetCategories()
        => Ok(_catalog.Categories.Select(ToDto).ToArray());

    /// <summary>Lists the units within a single category.</summary>
    /// <param name="category">The category name, e.g. "length".</param>
    /// <response code="200">The category was found.</response>
    /// <response code="404">No category with that name exists.</response>
    [HttpGet("{category}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<CategoryDto> GetCategory(string category)
    {
        if (!_catalog.TryGetCategory(category, out var found))
        {
            return Problem(
                title: "Category not found",
                detail: $"No category named '{category}' exists.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(ToDto(found));
    }

    private static CategoryDto ToDto(UnitCategory category) => new()
    {
        Name = category.Name,
        Units = category.Units.Select(u => new UnitDto
        {
            Name = u.Name,
            Symbol = u.Symbol,
            Aliases = u.Aliases,
        }).ToArray(),
    };
}
