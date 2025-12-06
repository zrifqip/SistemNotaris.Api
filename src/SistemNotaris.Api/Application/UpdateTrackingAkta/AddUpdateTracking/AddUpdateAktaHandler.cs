
using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Repositories.TrackingAKta;
using SistemNotaris.Api.Repositories.TrackingAktaUpdate;

namespace SistemNotaris.Api.Application.UpdateTrackingAkta.AddUpdateTracking;

internal sealed class AddUpdateAktaHandler : ICommandHandler<AddUpdateAktaCommand, Guid>
{
    private readonly ITrackingAktaUpdateRepository _updateAktaRepository;
    private readonly ITrackingAktaRepository _trackingAktaRepository;
    private readonly IUnitOfWork _unitOfWork;
    public AddUpdateAktaHandler(
        IUnitOfWork unitOfWork,
        ITrackingAktaUpdateRepository updateAktaRepository,
        ITrackingAktaRepository trackingAktaRepository)
    {
        _unitOfWork = unitOfWork;
        _updateAktaRepository = updateAktaRepository;
        _trackingAktaRepository = trackingAktaRepository;
    }

    public async Task<Result<Guid>> Handle(AddUpdateAktaCommand request, CancellationToken cancellationToken)
    {
        var trackingAkta = await _trackingAktaRepository.GetByIdAsync(request.IdTrackingAkta);
        if (trackingAkta is null)
            return Result.Failure<Guid>(TrackingAktaError.NotFound(request.IdTrackingAkta));
        var update = Entities.TrackingAktaUpdates.Create(
            request.IdTrackingAkta,
            request.Keterangan,
            request.Status,
            request.IdKaryawan
        );
        _updateAktaRepository.Add(update);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(update.Id);
    }
}