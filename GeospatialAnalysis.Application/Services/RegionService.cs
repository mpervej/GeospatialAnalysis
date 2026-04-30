using GeospatialAnalysis.Application.Interfaces;
using GeospatialAnalysis.Domain.Entities;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using NetTopologySuite.Geometries;

namespace GeospatialAnalysis.Application.Services;

public class RegionService : IRegionService
{
    private readonly IUnitOfWork _unitOfWork;
    private static readonly GeometryFactory GeometryFactory = new GeometryFactory(new PrecisionModel(), 4326);

    public RegionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<RegionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var region = await _unitOfWork.Regions.GetByIdAsync(id, cancellationToken);
        return region is null ? null : MapToDto(region);
    }

    public async Task<IEnumerable<RegionDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var regions = await _unitOfWork.Regions.GetAllAsync(cancellationToken);
        return regions.Select(MapToDto);
    }

    public async Task<IEnumerable<RegionDto>> GetRegionsContainingPointAsync(double longitude, double latitude, CancellationToken cancellationToken = default)
    {
        var point = GeometryFactory.CreatePoint(new Coordinate(longitude, latitude));
        var regions = await _unitOfWork.Regions.GetContainingPointAsync(point, cancellationToken);
        return regions.Select(MapToDto);
    }

    public async Task<RegionDto> CreateAsync(CreateRegionDto dto, CancellationToken cancellationToken = default)
    {
        var coordinates = BuildClosedRing(dto.Boundary.ToList());
        var ring = GeometryFactory.CreateLinearRing(coordinates);
        var polygon = GeometryFactory.CreatePolygon(ring);

        var region = new Region
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Boundary = polygon,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _unitOfWork.Regions.AddAsync(region, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(created);
    }

    public async Task<RegionDto> UpdateAsync(Guid id, UpdateRegionDto dto, CancellationToken cancellationToken = default)
    {
        var region = await _unitOfWork.Regions.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Region with id {id} not found.");

        var coordinates = BuildClosedRing(dto.Boundary.ToList());
        var ring = GeometryFactory.CreateLinearRing(coordinates);
        var polygon = GeometryFactory.CreatePolygon(ring);

        region.Name = dto.Name;
        region.Description = dto.Description;
        region.Boundary = polygon;
        region.UpdatedAt = DateTime.UtcNow;

        var updated = await _unitOfWork.Regions.UpdateAsync(region, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(updated);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var region = await _unitOfWork.Regions.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Region with id {id} not found.");

        await _unitOfWork.Regions.DeleteAsync(region.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static Coordinate[] BuildClosedRing(List<CoordinateDto> boundary)
    {
        var coords = boundary.Select(c => new Coordinate(c.Longitude, c.Latitude)).ToList();
        if (!coords[0].Equals2D(coords[^1]))
            coords.Add(coords[0]);
        return [.. coords];
    }

    private static RegionDto MapToDto(Region region) => new()
    {
        Id = region.Id,
        Name = region.Name,
        Description = region.Description,
        Boundary = region.Boundary.ExteriorRing.Coordinates
            .Select(c => new CoordinateDto { Longitude = c.X, Latitude = c.Y }),
        CreatedAt = region.CreatedAt,
        UpdatedAt = region.UpdatedAt
    };
}
