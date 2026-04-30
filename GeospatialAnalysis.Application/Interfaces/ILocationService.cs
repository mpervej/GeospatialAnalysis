using GeospatialAnalysis.Shared.DTOs;

namespace GeospatialAnalysis.Application.Interfaces;

public interface ILocationService
{
    Task<LocationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<LocationDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<LocationDto>> GetNearbyAsync(NearbyLocationsQueryDto query, CancellationToken cancellationToken = default);
    Task<IEnumerable<LocationDto>> GetWithinRegionAsync(Guid regionId, CancellationToken cancellationToken = default);
    Task<LocationDto> CreateAsync(CreateLocationDto dto, CancellationToken cancellationToken = default);
    Task<LocationDto> UpdateAsync(Guid id, UpdateLocationDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
