using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using MediatR;
using NetTopologySuite.Geometries;

namespace GeospatialAnalysis.Application.Features.Locations.Queries;

public record GetNearbyLocationsQuery(double Latitude, double Longitude, double RadiusMeters) : IRequest<IEnumerable<LocationDto>>;

public class GetNearbyLocationsQueryHandler : IRequestHandler<GetNearbyLocationsQuery, IEnumerable<LocationDto>>
{
    private readonly ILocationRepository _repository;
    private readonly GeometryFactory _geometryFactory;

    public GetNearbyLocationsQueryHandler(ILocationRepository repository, GeometryFactory geometryFactory)
    {
        _repository = repository;
        _geometryFactory = geometryFactory;
    }

    public async Task<IEnumerable<LocationDto>> Handle(GetNearbyLocationsQuery request, CancellationToken cancellationToken)
    {
        var center = _geometryFactory.CreatePoint(new Coordinate(request.Longitude, request.Latitude));
        var locations = await _repository.GetWithinRadiusAsync(center, request.RadiusMeters, cancellationToken);

        return locations.Select(l => new LocationDto
        {
            Id = l.Id,
            Name = l.Name,
            Description = l.Description,
            Latitude = l.Geometry.Y,
            Longitude = l.Geometry.X,
            CreatedAt = l.CreatedAt,
            UpdatedAt = l.UpdatedAt
        });
    }
}
