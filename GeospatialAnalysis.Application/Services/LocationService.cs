using GeospatialAnalysis.Application.Interfaces;
using GeospatialAnalysis.Domain.Entities;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using NetTopologySuite.Geometries;
using LocationEntity = GeospatialAnalysis.Domain.Entities.Location;

namespace GeospatialAnalysis.Application.Services;

public class LocationService : ILocationService
{
    private readonly IUnitOfWork _unitOfWork;
    private static readonly GeometryFactory GeometryFactory = new GeometryFactory(new PrecisionModel(), 4326);

    public LocationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<LocationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var location = await _unitOfWork.Locations.GetByIdAsync(id, cancellationToken);
        return location is null ? null : MapToDto(location);
    }

    public async Task<IEnumerable<LocationDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var locations = await _unitOfWork.Locations.GetAllAsync(cancellationToken);
        return locations.Select(MapToDto);
    }

    public async Task<IEnumerable<LocationDto>> GetNearbyAsync(NearbyLocationsQueryDto query, CancellationToken cancellationToken = default)
    {
        var center = GeometryFactory.CreatePoint(new Coordinate(query.Longitude, query.Latitude));
        var locations = await _unitOfWork.Locations.GetWithinRadiusAsync(center, query.RadiusMeters, cancellationToken);
        return locations.Select(MapToDto);
    }

    public async Task<IEnumerable<LocationDto>> GetWithinRegionAsync(Guid regionId, CancellationToken cancellationToken = default)
    {
        var region = await _unitOfWork.Regions.GetByIdAsync(regionId, cancellationToken)
            ?? throw new KeyNotFoundException($"Region with id {regionId} not found.");

        var locations = await _unitOfWork.Locations.GetWithinRegionAsync(region.Boundary, cancellationToken);
        return locations.Select(MapToDto);
    }

    public async Task<LocationDto> CreateAsync(CreateLocationDto dto, CancellationToken cancellationToken = default)
    {
        var location = new LocationEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Geometry = GeometryFactory.CreatePoint(new Coordinate(dto.Longitude, dto.Latitude)),
            CreatedAt = DateTime.UtcNow
        };

        var created = await _unitOfWork.Locations.AddAsync(location, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(created);
    }

    public async Task<LocationDto> UpdateAsync(Guid id, UpdateLocationDto dto, CancellationToken cancellationToken = default)
    {
        var location = await _unitOfWork.Locations.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Location with id {id} not found.");

        location.Name = dto.Name;
        location.Description = dto.Description;
        location.Geometry = GeometryFactory.CreatePoint(new Coordinate(dto.Longitude, dto.Latitude));
        location.UpdatedAt = DateTime.UtcNow;

        var updated = await _unitOfWork.Locations.UpdateAsync(location, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(updated);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var location = await _unitOfWork.Locations.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Location with id {id} not found.");

        await _unitOfWork.Locations.DeleteAsync(location.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static LocationDto MapToDto(LocationEntity location) => new()
    {
        Id = location.Id,
        Name = location.Name,
        Description = location.Description,
        Longitude = location.Geometry.X,
        Latitude = location.Geometry.Y,
        CreatedAt = location.CreatedAt,
        UpdatedAt = location.UpdatedAt
    };
}
