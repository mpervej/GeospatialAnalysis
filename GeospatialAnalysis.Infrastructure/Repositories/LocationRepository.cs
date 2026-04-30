using GeospatialAnalysis.Domain.Entities;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using LocationEntity = GeospatialAnalysis.Domain.Entities.Location;

namespace GeospatialAnalysis.Infrastructure.Repositories;

public class LocationRepository : ILocationRepository
{
    private readonly GeospatialDbContext _context;

    public LocationRepository(GeospatialDbContext context)
    {
        _context = context;
    }

    public async Task<LocationEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Locations.FindAsync([id], cancellationToken);

    public async Task<IEnumerable<LocationEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Locations.ToListAsync(cancellationToken);

    public async Task<IEnumerable<LocationEntity>> GetWithinRadiusAsync(Point center, double radiusMeters, CancellationToken cancellationToken = default)
        => await _context.Locations
            .Where(l => l.Geometry.IsWithinDistance(center, radiusMeters))
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<LocationEntity>> GetWithinRegionAsync(Polygon boundary, CancellationToken cancellationToken = default)
        => await _context.Locations
            .Where(l => boundary.Contains(l.Geometry))
            .ToListAsync(cancellationToken);

    public async Task<LocationEntity> AddAsync(LocationEntity location, CancellationToken cancellationToken = default)
    {
        var entry = await _context.Locations.AddAsync(location, cancellationToken);
        return entry.Entity;
    }

    public Task<LocationEntity> UpdateAsync(LocationEntity location, CancellationToken cancellationToken = default)
    {
        _context.Locations.Update(location);
        return Task.FromResult(location);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var location = await GetByIdAsync(id, cancellationToken);
        if (location is not null)
            _context.Locations.Remove(location);
    }
}
