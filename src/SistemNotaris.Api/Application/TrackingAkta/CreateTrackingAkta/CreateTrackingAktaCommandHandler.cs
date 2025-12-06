using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Repositories.Akta;
using SistemNotaris.Api.Repositories.Client;
using SistemNotaris.Api.Repositories.Karyawan;
using SistemNotaris.Api.Repositories.TrackingAKta;

namespace SistemNotaris.Api.Application.TrackingAkta.CreateTrackingAkta;

internal sealed class CreateTrackingAktaCommandHandler : ICommandHandler<CreateTrackingAktaCommand, Guid>
{
    private readonly IAktaRepository _aktaRepository;
    private readonly IKaryawanRepository _karyawanRepository;
    private readonly ITrackingAktaRepository _trackingAktaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTrackingAktaCommandHandler(
        IUnitOfWork unitOfWork,
        IClientRepository clientRepository,
        ITrackingAktaRepository trackingAktaRepository,
        IAktaRepository aktaRepository,
        IKaryawanRepository karyawanRepository)
    {
        _unitOfWork = unitOfWork;
        _trackingAktaRepository = trackingAktaRepository;
        _aktaRepository = aktaRepository;
        _karyawanRepository = karyawanRepository;
    }

    public async Task<Result<Guid>> Handle(CreateTrackingAktaCommand request, CancellationToken cancellationToken)
    {
        var akta = await _aktaRepository.GetByIdAsync(request.AktaId);
        if (akta is null)
        {
            return Result.Failure<Guid>(TrackingAktaError.NotFound(request.AktaId));
        }

        var karyawan = await _karyawanRepository.GetByIdAsync(request.KaryawanId);
        if (karyawan is null)
        {
            return Result.Failure<Guid>(TrackingAktaError.NotFound(request.KaryawanId));
        }

        var tracking = Entities.TrackingAkta.CreateTrackingAkta(
            request.AktaId,
            request.KaryawanId,
            request.DeskripsiAkta
        );

        _trackingAktaRepository.Add(tracking);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(tracking.Id);
    }
}