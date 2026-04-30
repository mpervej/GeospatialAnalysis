using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using MediatR;

namespace GeospatialAnalysis.Application.Features.Locations.Queries;

public record GetAllLocationsQuery : IRequest<IEnumerable<LocationDto>>;

public class GetAllLocationsQueryHandler : IRequestHandler<GetAllLocationsQuery, IEnumerable<LocationDto>>
{
    private readonly ILocationRepository _repository;

    public GetAllLocationsQueryHandler(ILocationRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<LocationDto>> Handle(GetAllLocationsQuery request, CancellationToken cancellationToken)
    {
        var locations = await _repository.GetAllAsync(cancellationToken);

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
