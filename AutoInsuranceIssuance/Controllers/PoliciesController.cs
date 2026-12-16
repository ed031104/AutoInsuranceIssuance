using AutoInsuranceIssuance.Application.Features.Policies;
using AutoInsuranceIssuance.Application.Features.Policies.CancelPolicy;
using AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy;
using AutoInsuranceIssuance.Application.Features.Policies.GetPolicies;
using AutoInsuranceIssuance.Application.Features.Policies.GetPolicy;
using AutoInsuranceIssuance.extension;
using Microsoft.AspNetCore.Mvc;

namespace AutoInsuranceIssuance.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PoliciesController(
    CreatePolicyUseCase createPolicyUseCase,
    CancelPolicyUseCase cancelPolicyUseCase,
    GetPolicyUseCase getPolicyUseCase,
    GetPoliciesResponse getPoliciesUseCase
) : ControllerBase
{
    [HttpPost]
    [Route("/issue")]
    [ProducesResponseType(typeof(CreatePolicyResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult> Issue([FromBody] CreatePolicyRequest request, CancellationToken cancellationToken)
    {
        var result = await createPolicyUseCase.ExecuteAsync(request, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { policyNumber = result.Value.PolicyNumber }, result.Value)
            : result.ToProblemDetails();
    }

    [HttpGet]
    [Route("{int:policyNumber}")]
    [ProducesResponseType(typeof(GetPolicyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Get(int policyNumber, CancellationToken cancellationToken)
    {
        var result = await getPolicyUseCase.ExecuteAsync(policyNumber, cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblemDetails();
    }

    [HttpGet]
    [Route("")]
    [ProducesResponseType(typeof(GetPoliciesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await getPoliciesUseCase.ExecuteAsync(cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblemDetails();
    }

    [HttpDelete("{int:id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await cancelPolicyUseCase.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess
            ? Ok()
            : result.ToProblemDetails();
    }
}