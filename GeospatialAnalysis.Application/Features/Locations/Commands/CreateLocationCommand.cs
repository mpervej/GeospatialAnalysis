using LocationEntity = GeospatialAnalysis.Domain.Entities.Location;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using MediatR;
using NetTopologySuite.Geometries;

namespace GeospatialAnalysis.Application.Features.Locations.Commands;

public record CreateLocationCommand(CreateLocationDto Dto) : IRequest<LocationDto>;

public class CreateLocationCommandHandler : IRequestHandler<CreateLocationCommand, LocationDto>
{
    private readonly ILocationRepository _repository;
    private readonly GeometryFactory _geometryFactory;

    public CreateLocationCommandHandler(ILocationRepository repository, GeometryFactory geometryFactory)
    {
        _repository = repository;
        _geometryFactory = geometryFactory;
    }

    public async Task<LocationDto> Handle(CreateLocationCommand request, CancellationToken cancellationToken)
    {
        var point = _geometryFactory.CreatePoint(new Coordinate(request.Dto.Longitude, request.Dto.Latitude));

        var location = new LocationEntity
        {
            Name = request.Dto.Name,
            Description = request.Dto.Description,
            Geometry = point
        };

        var created = await _repository.AddAsync(location, cancellationToken);

        return new LocationDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            Latitude = created.Geometry.Y,
            Longitude = created.Geometry.X,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt
        };
    }
}
