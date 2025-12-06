using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Repositories.TrackingAKta;
using SistemNotaris.Api.Repositories.TrackingAktaUpdate;
using SistemNotaris.Api.Contracts.UpdateTrackingAkta;

namespace SistemNotaris.Api.Application.UpdateTrackingAkta.GetUpdateTracking;

internal sealed  class GetUpdateTrackingQueryHandler : IQueryHandler<GetUpdateTrackingQuery, TrackingAktaResponse>
{
    private readonly ITrackingAktaUpdateRepository _trackingAktaUpdateRepository;
    private readonly ITrackingAktaRepository _trackingAktaRepository;
    public GetUpdateTrackingQueryHandler(ITrackingAktaUpdateRepository trackingAktaUpdateRepository, ITrackingAktaRepository trackingAktaRepository)
    {
        _trackingAktaUpdateRepository = trackingAktaUpdateRepository;
        _trackingAktaRepository = trackingAktaRepository;
    }
    public async Task<Result<TrackingAktaResponse>> Handle(GetUpdateTrackingQuery request, CancellationToken cancellationToken)
    {
        var trackingAkta = await _trackingAktaRepository.GetDetailTrackingAsync(request.TrackingId);
        if (trackingAkta is null)
        {
            return Result.Failure<TrackingAktaResponse>(TrackingAktaError.NotFound(request.TrackingId));
        }
        var updates = await _trackingAktaUpdateRepository.GetByTrackingIdAsync(request.TrackingId);
        var response = new TrackingAktaResponse
        {
            Id = trackingAkta.Id,
            NamaAkta = trackingAkta.NamaAkta,
            Status = trackingAkta.Status,
            DeskripsiPengerjaan = trackingAkta.DeskripsiPengerjaan,
            createdAt = trackingAkta.createdAt,
            NamaClient = trackingAkta.NamaClient,
            NamaKaryawan = trackingAkta.NamaKaryawan,
            Updates = updates
            
        };
        return Result.Success(response);
    }
}