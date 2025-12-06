using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Repositories.TrackingAKta;

namespace SistemNotaris.Api.Application.TrackingAkta.UpdateTrackingAkta.CompleteAkta;

internal sealed class CompleteAktaCommandHandler : ICommandHandler<CompleteAktaCommand>
{
    private readonly ITrackingAktaRepository _trackingAktaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompleteAktaCommandHandler(
        IUnitOfWork unitOfWork,
        ITrackingAktaRepository trackingAktaRepository
        )
    {
        _unitOfWork = unitOfWork;
        _trackingAktaRepository = trackingAktaRepository;
    }

    public async Task<Result> Handle(CompleteAktaCommand request, CancellationToken cancellationToken)
    {
        var trackingAkta = await _trackingAktaRepository.GetByIdAsync(request.TrackingAktaId);
        if (trackingAkta is null)
            return Result.Failure(TrackingAktaError.NotFound(request.TrackingAktaId));

        var result = trackingAkta.FinishTrackingAkta(DateTime.Now);
        if (result.IsFailure)
            return Result.Failure(result.Error);
        _trackingAktaRepository.Update(result.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}