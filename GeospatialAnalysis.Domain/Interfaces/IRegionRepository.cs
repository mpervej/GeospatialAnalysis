using GeospatialAnalysis.Domain.Entities;
using NetTopologySuite.Geometries;

namespace GeospatialAnalysis.Domain.Interfaces;

public interface IRegionRepository
{
    Task<IEnumerable<Region>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Region?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Region>> GetContainingPointAsync(Point point, CancellationToken cancellationToken = default);
    Task<Region> AddAsync(Region region, CancellationToken cancellationToken = default);
    Task UpdateAsync(Region region, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
