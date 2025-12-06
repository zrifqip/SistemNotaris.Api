using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Entities;

namespace SistemNotaris.Api.Repositories.TrackingAKta;

public interface ITrackingAktaRepository
{
    Task<TrackingAkta?> GetByIdAsync(Guid id);
    Task<TrackingAktaResponse?> GetDetailTrackingAsync(Guid id);
    Task<List<TrackingAktaResponse>> GetAllTrackingAsync();
    void Delete(TrackingAkta trackingAkta);
    void Add(TrackingAkta trackingAkta);
    void Update(TrackingAkta trackingAkta);
}