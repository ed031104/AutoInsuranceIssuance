using AutoInsuranceIssuance.Application.Features.Customer.CreateCustomer;
using AutoInsuranceIssuance.Application.Features.Customer.DeleteCustomer;
using AutoInsuranceIssuance.Application.Features.Customer.GetCustomer;
using AutoInsuranceIssuance.Application.Features.Customer.GetCustomers;
using AutoInsuranceIssuance.extension;
using Microsoft.AspNetCore.Mvc;

namespace AutoInsuranceIssuance.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CustomerController(
    CreateCustomerUseCase createCustomerUseCase,
    GetCustomerUseCase getCustomerUseCase,
    GetCustomersUseCase getCustomersUseCase,
    DeleteCustomerUseCase deleteCustomerUseCase
) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateCustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Create([FromBody] CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var result = await createCustomerUseCase.ExecuteAsync(request, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : result.ToProblemDetails();
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GetCustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await getCustomerUseCase.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblemDetails();
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GetCustomerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await getCustomersUseCase.ExecuteAsync(cancellationToken);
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
        var result = await deleteCustomerUseCase.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : result.ToProblemDetails();
    }
}