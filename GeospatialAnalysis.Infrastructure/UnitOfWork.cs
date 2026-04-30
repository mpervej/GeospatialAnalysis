using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Infrastructure.Data;
using GeospatialAnalysis.Infrastructure.Repositories;

namespace GeospatialAnalysis.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly GeospatialDbContext _context;
    private ILocationRepository? _locations;
    private IRegionRepository? _regions;

    public UnitOfWork(GeospatialDbContext context)
    {
        _context = context;
    }

    public ILocationRepository Locations => _locations ??= new LocationRepository(_context);
    public IRegionRepository Regions => _regions ??= new RegionRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
