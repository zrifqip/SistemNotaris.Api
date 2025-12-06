using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Repositories.TrackingAKta;

namespace SistemNotaris.Api.Application.TrackingAkta.UpdateTrackingAkta.CancelAkta;

internal sealed class CancelAktaCommandHandler : ICommandHandler<CancelAktaCommand, Guid>
{
    private readonly ITrackingAktaRepository _trackingAktaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelAktaCommandHandler(ITrackingAktaRepository trackingAktaRepository, IUnitOfWork unitOfWork)
    {
        _trackingAktaRepository = trackingAktaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CancelAktaCommand request, CancellationToken cancellationToken)
    {
        var trackingAkta = await _trackingAktaRepository.GetByIdAsync(request.TrackingId);
        if (trackingAkta is null) 
            return Result.Failure<Guid>(TrackingAktaError.NotFound(request.TrackingId));
        
        var result = trackingAkta.CancelTrackingAkta(request.Keterangan, DateTime.UtcNow);
        _trackingAktaRepository.Update(result.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success(request.TrackingId);
    }
}