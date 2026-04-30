using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using MediatR;
using NetTopologySuite.IO;

namespace GeospatialAnalysis.Application.Features.Regions.Queries;

public record GetAllRegionsQuery : IRequest<IEnumerable<RegionDto>>;

public class GetAllRegionsQueryHandler : IRequestHandler<GetAllRegionsQuery, IEnumerable<RegionDto>>
{
    private readonly IRegionRepository _repository;
    private readonly WKTWriter _wktWriter;

    public GetAllRegionsQueryHandler(IRegionRepository repository)
    {
        _repository = repository;
        _wktWriter = new WKTWriter();
    }

    public async Task<IEnumerable<RegionDto>> Handle(GetAllRegionsQuery request, CancellationToken cancellationToken)
    {
        var regions = await _repository.GetAllAsync(cancellationToken);

        return regions.Select(r => new RegionDto
        {
            Id = r.Id,
            Name = r.Name,
            Description = r.Description,
            BoundaryWkt = _wktWriter.Write(r.Boundary),
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        });
    }
}
