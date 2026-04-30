using GeospatialAnalysis.Domain.Entities;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using MediatR;
using NetTopologySuite.IO;

namespace GeospatialAnalysis.Application.Features.Regions.Commands;

public record CreateRegionCommand(CreateRegionDto Dto) : IRequest<RegionDto>;

public class CreateRegionCommandHandler : IRequestHandler<CreateRegionCommand, RegionDto>
{
    private readonly IRegionRepository _repository;
    private readonly WKTReader _wktReader;
    private readonly WKTWriter _wktWriter;

    public CreateRegionCommandHandler(IRegionRepository repository)
    {
        _repository = repository;
        _wktReader = new WKTReader();
        _wktWriter = new WKTWriter();
    }

    public async Task<RegionDto> Handle(CreateRegionCommand request, CancellationToken cancellationToken)
    {
        var boundary = _wktReader.Read(request.Dto.BoundaryWkt);

        var region = new Region
        {
            Name = request.Dto.Name,
            Description = request.Dto.Description,
            Boundary = boundary
        };

        var created = await _repository.AddAsync(region, cancellationToken);

        return new RegionDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            BoundaryWkt = _wktWriter.Write(created.Boundary),
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt
        };
    }
}
