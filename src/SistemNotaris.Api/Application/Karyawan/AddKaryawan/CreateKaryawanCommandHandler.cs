using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Karyawan;
using SistemNotaris.Api.Repositories.Karyawan;

namespace SistemNotaris.Api.Application.Karyawan.AddKaryawan;

internal sealed class CreateKaryawanCommandHandler : ICommandHandler<CreateKaryawanCommand, CreateKaryawanResponse>
{
    private readonly IKaryawanRepository _karyawanRepository;
    private readonly IUnitOfWork _unitOfWork;
    public CreateKaryawanCommandHandler(IKaryawanRepository karyawanRepository, IUnitOfWork unitOfWork)
    {
        _karyawanRepository = karyawanRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<CreateKaryawanResponse>> Handle(CreateKaryawanCommand request, CancellationToken cancellationToken)
    {
        var karyawan = Entities.Karyawan.Create(request.Nama, request.NoTelfon);
        var existingKaryawan = await _karyawanRepository.GetByIdAsync(karyawan.Id);
        if (existingKaryawan != null)
        {
            return Result.Failure<CreateKaryawanResponse>(KaryawanError.AlreadyExists(karyawan.Id));
        }
        _karyawanRepository.Add(karyawan);
        var response = new CreateKaryawanResponse
        {
            Id = karyawan.Id,
        };
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(response);
    }
}