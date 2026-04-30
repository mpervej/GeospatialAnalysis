namespace GeospatialAnalysis.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ILocationRepository Locations { get; }
    IRegionRepository Regions { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
