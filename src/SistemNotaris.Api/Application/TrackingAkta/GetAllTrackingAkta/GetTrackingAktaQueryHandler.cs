using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Repositories.TrackingAKta;

namespace SistemNotaris.Api.Application.TrackingAkta.GetAllTrackingAkta;

internal sealed class GetTrackingAktaQueryHandler : IQueryHandler<GetTrackingAktaQuery, List<TrackingResponse>>
{
    private readonly ITrackingAktaRepository _trackingAktaRepository;

    public GetTrackingAktaQueryHandler(ITrackingAktaRepository trackingAktaRepository)
    {
        _trackingAktaRepository = trackingAktaRepository;
    }

    public async Task<Result<List<TrackingResponse>>> Handle(GetTrackingAktaQuery request,
        CancellationToken cancellationToken)
    {
        var trackingsAkta = await _trackingAktaRepository.GetAllTrackingAsync();
        var response = trackingsAkta.Select(tracking => new TrackingResponse
        {
            Id = tracking.Id,
            NamaAkta = tracking.NamaAkta,
            NamaClient = tracking.NamaClient,
            NamaKaryawan = tracking.NamaKaryawan,
            TugasSekarang = tracking.DeskripsiPengerjaan,
            UpdatedAt = tracking.createdAt
        }).ToList();
        return Result.Success(response);
    }
}