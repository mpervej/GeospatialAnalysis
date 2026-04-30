using GeospatialAnalysis.Domain.Interfaces;
using MediatR;

namespace GeospatialAnalysis.Application.Features.Locations.Commands;

public record DeleteLocationCommand(int Id) : IRequest<bool>;

public class DeleteLocationCommandHandler : IRequestHandler<DeleteLocationCommand, bool>
{
    private readonly ILocationRepository _repository;

    public DeleteLocationCommandHandler(ILocationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteLocationCommand request, CancellationToken cancellationToken)
    {
        var location = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (location is null) return false;

        await _repository.DeleteAsync(request.Id, cancellationToken);
        return true;
    }
}
