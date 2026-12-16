using Microsoft.AspNetCore.Mvc;

namespace AutoInsuranceIssuance.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PoliciesController : ControllerBase
{
    [HttpPost]
    [Route("/api/policies/issue")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status200OK)]
    public Task<ActionResult> Issue(CancellationToken cancellationToken)
    {
        return Task.FromResult<ActionResult>(new OkResult());
    }

    [HttpGet]
    [Route("{string:policyNumber}")]
    public Task<ActionResult> Get(string policyNumber, CancellationToken cancellationToken)
    {
        return Task.FromResult<ActionResult>(new OkResult());
    }
    
    [HttpGet]
    public Task<ActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Task.FromResult<ActionResult>(new OkResult());
    }
    
    [HttpDelete("{string:policyNumber}")]
    public Task<ActionResult> Delete(string policyNumber, CancellationToken cancellationToken)
    {
        return Task.FromResult<ActionResult>(new OkResult());
    }
}