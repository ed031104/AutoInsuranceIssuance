using AutoInsuranceIssuance.Application.Features.Vehicle.CreateVehicle;
using AutoInsuranceIssuance.Application.Features.Vehicle.DeleteVehicle;
using AutoInsuranceIssuance.Application.Features.Vehicle.GetVehicle;
using AutoInsuranceIssuance.Application.Features.Vehicle.GetVehicles;
using AutoInsuranceIssuance.extension;
using Microsoft.AspNetCore.Mvc;

namespace AutoInsuranceIssuance.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VehicleController(
    CreateVehicleUseCase createVehicleUseCase,
    GetVehicleUseCase getVehicleUseCase,
    GetVehicles getVehiclesUseCase,
    DeleteVehicleUseCase deleteVehicleUseCase
) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateVehicleResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Create([FromBody] CreateVehicleRequest request)
    {
        var result = await createVehicleUseCase.ExecuteAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : result.ToProblemDetails();
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GetVehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await getVehicleUseCase.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblemDetails();
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GetVehicleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await getVehiclesUseCase.ExecuteAsync(cancellationToken);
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
        var result = await deleteVehicleUseCase.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : result.ToProblemDetails();
    }
}