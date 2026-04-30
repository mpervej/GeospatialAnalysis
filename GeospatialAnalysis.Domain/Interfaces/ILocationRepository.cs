using GeospatialAnalysis.Domain.Entities;
using NetTopologySuite.Geometries;
using LocationEntity = GeospatialAnalysis.Domain.Entities.Location;

namespace GeospatialAnalysis.Domain.Interfaces;

public interface ILocationRepository
{
    Task<LocationEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<LocationEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<LocationEntity>> GetWithinRadiusAsync(Point center, double radiusMeters, CancellationToken cancellationToken = default);
    Task<IEnumerable<LocationEntity>> GetWithinRegionAsync(Polygon boundary, CancellationToken cancellationToken = default);
    Task<LocationEntity> AddAsync(LocationEntity location, CancellationToken cancellationToken = default);
    Task<LocationEntity> UpdateAsync(LocationEntity location, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
