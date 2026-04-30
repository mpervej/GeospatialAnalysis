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

    public async Task<Region?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Regions.FindAsync([id], cancellationToken);

    public async Task<IEnumerable<Region>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Regions.ToListAsync(cancellationToken);

    public async Task<IEnumerable<Region>> GetContainingPointAsync(Point point, CancellationToken cancellationToken = default)
        => await _context.Regions
            .Where(r => r.Boundary.Contains(point))
            .ToListAsync(cancellationToken);

    public async Task<Region> AddAsync(Region region, CancellationToken cancellationToken = default)
    {
        var entry = await _context.Regions.AddAsync(region, cancellationToken);
        return entry.Entity;
    }

    public Task<Region> UpdateAsync(Region region, CancellationToken cancellationToken = default)
    {
        _context.Regions.Update(region);
        return Task.FromResult(region);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var region = await GetByIdAsync(id, cancellationToken);
        if (region is not null)
            _context.Regions.Remove(region);
    }
}
