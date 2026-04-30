using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using MediatR;

namespace GeospatialAnalysis.Application.Features.Locations.Queries;

public record GetLocationByIdQuery(int Id) : IRequest<LocationDto?>;

public class GetLocationByIdQueryHandler : IRequestHandler<GetLocationByIdQuery, LocationDto?>
{
    private readonly ILocationRepository _repository;

    public GetLocationByIdQueryHandler(ILocationRepository repository)
    {
        _repository = repository;
    }

    public async Task<LocationDto?> Handle(GetLocationByIdQuery request, CancellationToken cancellationToken)
    {
        var location = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (location is null) return null;

        return new LocationDto
        {
            Id = location.Id,
            Name = location.Name,
            Description = location.Description,
            Latitude = location.Geometry.Y,
            Longitude = location.Geometry.X,
            CreatedAt = location.CreatedAt,
            UpdatedAt = location.UpdatedAt
        };
    }
}
