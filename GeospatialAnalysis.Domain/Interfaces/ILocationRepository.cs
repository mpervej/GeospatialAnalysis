using LocationEntity = GeospatialAnalysis.Domain.Entities.Location;
using NetTopologySuite.Geometries;

namespace GeospatialAnalysis.Domain.Interfaces;

public interface ILocationRepository
{
    Task<IEnumerable<LocationEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<LocationEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<LocationEntity>> GetWithinRadiusAsync(Point center, double radiusMeters, CancellationToken cancellationToken = default);
    Task<LocationEntity> AddAsync(LocationEntity location, CancellationToken cancellationToken = default);
    Task UpdateAsync(LocationEntity location, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
