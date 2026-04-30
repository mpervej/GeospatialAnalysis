using GeospatialAnalysis.Application.Features.Locations.Commands;
using GeospatialAnalysis.Application.Features.Locations.Queries;
using GeospatialAnalysis.Shared.DTOs;
using GeospatialAnalysis.Shared.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GeospatialAnalysis.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LocationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LocationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllLocationsQuery(), cancellationToken);
        return Ok(ApiResponse<IEnumerable<LocationDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<LocationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetLocationByIdQuery(id), cancellationToken);
        if (result is null) return NotFound();
        return Ok(ApiResponse<LocationDto>.Ok(result));
    }

    [HttpGet("nearby")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LocationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNearby([FromQuery] NearbySearchDto search, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetNearbyLocationsQuery(search.Latitude, search.Longitude, search.RadiusMeters),
            cancellationToken);
        return Ok(ApiResponse<IEnumerable<LocationDto>>.Ok(result));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LocationDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateLocationDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateLocationCommand(dto), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<LocationDto>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteLocationCommand(id), cancellationToken);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
