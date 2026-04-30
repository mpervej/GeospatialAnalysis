using GeospatialAnalysis.Application.Features.Regions.Commands;
using GeospatialAnalysis.Application.Features.Regions.Queries;
using GeospatialAnalysis.Shared.DTOs;
using GeospatialAnalysis.Shared.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GeospatialAnalysis.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RegionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<RegionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllRegionsQuery(), cancellationToken);
        return Ok(ApiResponse<IEnumerable<RegionDto>>.Ok(result));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RegionDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateRegionDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateRegionCommand(dto), cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, ApiResponse<RegionDto>.Ok(result));
    }
}
