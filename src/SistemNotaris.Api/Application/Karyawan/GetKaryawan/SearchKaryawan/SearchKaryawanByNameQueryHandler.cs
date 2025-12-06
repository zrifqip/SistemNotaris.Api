using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Karyawan;
using SistemNotaris.Api.Repositories.Karyawan;

namespace SistemNotaris.Api.Application.Karyawan.GetKaryawan.SearchKaryawan;

internal sealed class SearchKaryawanByNameQueryHandler : IQueryHandler<SearchKaryawanByNameQuery, List<KaryawanResponse>>
{
    private readonly IKaryawanRepository _karyawanRepository;
    public SearchKaryawanByNameQueryHandler( IKaryawanRepository karyawanRepository)
    {
        _karyawanRepository = karyawanRepository;
    }

    public async Task<Result<List<KaryawanResponse>>> Handle(SearchKaryawanByNameQuery request, CancellationToken cancellationToken)
    {
        var karyawans = await _karyawanRepository.SearchByNameAsync(request.Name);
        var response = karyawans.Select(karyawan => new KaryawanResponse
        {
            Id = karyawan.Id,
            Nama = karyawan.Nama,
            NoTelfon = karyawan.NoTelepon,
            Record = karyawan.Record,
            IsOnline = karyawan.IsOnline ? "Online" : "Offline",
            TerakhirOnline = OnlineStatusService.GetOnlineStatus(karyawan)
        }).ToList();
        return Result.Success(response);
    }
}