using AutoInsuranceIssuance.Application.Features.Coverage.CreateCoverage;
using AutoInsuranceIssuance.Application.Features.Coverage.DeleteCoverage;
using AutoInsuranceIssuance.Application.Features.Coverage.GetCoverage;
using AutoInsuranceIssuance.Application.Features.Coverage.GetCoverages;
using AutoInsuranceIssuance.extension;
using Microsoft.AspNetCore.Mvc;

namespace AutoInsuranceIssuance.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CoverageController(
    CreateCoverageUseCase createCoverageUseCase,
    GetCoverageUseCase getCoverageUseCase,
    GetCoveragesUseCase getCoveragesUseCase,
    DeleteCoverageUseCase deleteCoverageUseCase
) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateCoverageResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Create([FromBody] CreateCoverageRequest request, CancellationToken cancellationToken)
    {
        var result = await createCoverageUseCase.ExecuteAsync(request, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : result.ToProblemDetails();
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GetCoverageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await getCoverageUseCase.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblemDetails();
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GetCoverageResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await getCoveragesUseCase.ExecuteAsync(cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblemDetails();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await deleteCoverageUseCase.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : result.ToProblemDetails();
    }
}