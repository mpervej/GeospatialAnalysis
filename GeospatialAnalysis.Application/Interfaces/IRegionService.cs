using GeospatialAnalysis.Shared.DTOs;

namespace GeospatialAnalysis.Application.Interfaces;

public interface IRegionService
{
    Task<RegionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<RegionDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<RegionDto>> GetRegionsContainingPointAsync(double longitude, double latitude, CancellationToken cancellationToken = default);
    Task<RegionDto> CreateAsync(CreateRegionDto dto, CancellationToken cancellationToken = default);
    Task<RegionDto> UpdateAsync(Guid id, UpdateRegionDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
