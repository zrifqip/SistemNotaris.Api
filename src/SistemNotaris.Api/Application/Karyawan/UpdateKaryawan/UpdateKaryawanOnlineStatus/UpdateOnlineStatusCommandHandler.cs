using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Karyawan;
using SistemNotaris.Api.Repositories.Karyawan;

namespace SistemNotaris.Api.Application.Karyawan.UpdateKaryawan.UpdateKaryawanOnlineStatus;

internal sealed class UpdateOnlineStatusCommandHandler : ICommandHandler<UpdateOnlineStatusCommand>  
{
    private readonly IKaryawanRepository _karyawanRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public UpdateOnlineStatusCommandHandler(
        IKaryawanRepository karyawanRepository,
        IUnitOfWork unitOfWork)
    {
        _karyawanRepository = karyawanRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(UpdateOnlineStatusCommand request, CancellationToken cancellationToken)  {
        var karyawan = await _karyawanRepository.GetByIdAsync(request.Id);
        if (karyawan == null)
        {
            return Result.Failure(KaryawanError.NotFound(request.Id));
        }

        var result = karyawan.UpdateOnlineStatus(request.IsOnline);
        if (result.IsFailure)
        {
            return Result.Failure(result.Error);
        }
        _karyawanRepository.Update(result.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(request.Id);
    }
}