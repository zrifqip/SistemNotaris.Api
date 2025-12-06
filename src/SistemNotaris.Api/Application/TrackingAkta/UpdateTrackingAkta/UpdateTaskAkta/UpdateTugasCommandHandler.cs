using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Repositories.TrackingAKta;

namespace SistemNotaris.Api.Application.TrackingAkta.UpdateTrackingAkta.UpdateTaskAkta;

internal sealed class UpdateTugasCommandHandler : ICommandHandler<UpdateTugasCommand, Guid>
{
    private readonly ITrackingAktaRepository _trackingAktaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTugasCommandHandler(
        ITrackingAktaRepository trackingAktaRepository,
        IUnitOfWork unitOfWork)
    {
        _trackingAktaRepository = trackingAktaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(UpdateTugasCommand request, CancellationToken cancellationToken)
    {
        var trackingAkta = await _trackingAktaRepository.GetByIdAsync(request.TrackingAktaId);
        if (trackingAkta is null)
            return Result.Failure<Guid>(TrackingAktaError.NotFound(request.TrackingAktaId));

        var result = trackingAkta.UpdateTrackingAkta(request.KaryawanId, request.TugasSekarang);
        if (result.IsFailure)
            return Result.Failure<Guid>(TrackingAktaError.NotFound(request.TrackingAktaId));
        _trackingAktaRepository.Update(result.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(request.TrackingAktaId);

    }
}
