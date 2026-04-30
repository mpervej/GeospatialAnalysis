using GeospatialAnalysis.Domain.Entities;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace GeospatialAnalysis.Infrastructure.Repositories;

public class RegionRepository : IRegionRepository
{
    private readonly GeospatialDbContext _context;

    public RegionRepository(GeospatialDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Region>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Regions.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<Region?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Regions.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IEnumerable<Region>> GetContainingPointAsync(Point point, CancellationToken cancellationToken = default)
        => await _context.Regions
            .AsNoTracking()
            .Where(r => r.Boundary.Contains(point))
            .ToListAsync(cancellationToken);

    public async Task<Region> AddAsync(Region region, CancellationToken cancellationToken = default)
    {
        region.CreatedAt = DateTime.UtcNow;
        region.UpdatedAt = DateTime.UtcNow;
        _context.Regions.Add(region);
        await _context.SaveChangesAsync(cancellationToken);
        return region;
    }

    public async Task UpdateAsync(Region region, CancellationToken cancellationToken = default)
    {
        region.UpdatedAt = DateTime.UtcNow;
        _context.Regions.Update(region);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var region = await _context.Regions.FindAsync([id], cancellationToken);
        if (region is not null)
        {
            _context.Regions.Remove(region);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
