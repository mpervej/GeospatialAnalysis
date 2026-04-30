using LocationEntity = GeospatialAnalysis.Domain.Entities.Location;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace GeospatialAnalysis.Infrastructure.Repositories;

public class LocationRepository : ILocationRepository
{
    private readonly GeospatialDbContext _context;

    public LocationRepository(GeospatialDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LocationEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Locations.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<LocationEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Locations.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public async Task<IEnumerable<LocationEntity>> GetWithinRadiusAsync(Point center, double radiusMeters, CancellationToken cancellationToken = default)
        => await _context.Locations
            .AsNoTracking()
            .Where(l => l.Geometry.IsWithinDistance(center, radiusMeters))
            .ToListAsync(cancellationToken);

    public async Task<LocationEntity> AddAsync(LocationEntity location, CancellationToken cancellationToken = default)
    {
        location.CreatedAt = DateTime.UtcNow;
        location.UpdatedAt = DateTime.UtcNow;
        _context.Locations.Add(location);
        await _context.SaveChangesAsync(cancellationToken);
        return location;
    }

    public async Task UpdateAsync(LocationEntity location, CancellationToken cancellationToken = default)
    {
        location.UpdatedAt = DateTime.UtcNow;
        _context.Locations.Update(location);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var location = await _context.Locations.FindAsync([id], cancellationToken);
        if (location is not null)
        {
            _context.Locations.Remove(location);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
