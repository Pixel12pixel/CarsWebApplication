
using Cars.Application.Features.Features.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cars.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FeatureController : ControllerBase
{
    private readonly ISender _mediator;
    
    public FeatureController(ISender mediator)
    {
        _mediator = mediator;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllFeatures(CancellationToken cancellationToken)
    {
        var query = new GetAllFeaturesQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result.Value);
    }
}