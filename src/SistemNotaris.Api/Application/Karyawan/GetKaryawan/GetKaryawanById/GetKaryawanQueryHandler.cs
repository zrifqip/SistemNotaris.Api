using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Karyawan;
using SistemNotaris.Api.Repositories.Karyawan;

namespace SistemNotaris.Api.Application.Karyawan.GetKaryawan.GetKaryawanById;

internal sealed class GetKaryawanQueryHandler : IQueryHandler<GetKaryawanQuery, KaryawanResponse>
{
    private readonly IKaryawanRepository _karyawanRepository;
    
    public GetKaryawanQueryHandler(IKaryawanRepository karyawanRepository)
    {
        _karyawanRepository = karyawanRepository;
    }

    public async Task<Result<KaryawanResponse>> Handle(GetKaryawanQuery request, CancellationToken cancellationToken)
    {
        var karyawan = await _karyawanRepository.GetByIdAsync(request.IdKaryawan);
        if (karyawan is null)
        {
            return Result.Failure<KaryawanResponse>(KaryawanError.NotFound(request.IdKaryawan));
        }
        string terakhirOnline = OnlineStatusService.GetOnlineStatus(karyawan);
        var response = new KaryawanResponse
        {
            Id = karyawan.Id,
            Nama = karyawan.Nama,
            NoTelfon = karyawan.NoTelepon,
            Record = karyawan.Record,
            TerakhirOnline = terakhirOnline,
            IsOnline = karyawan.IsOnline ? "Online" : "Offline"
        };
        return response;
        
    }
}