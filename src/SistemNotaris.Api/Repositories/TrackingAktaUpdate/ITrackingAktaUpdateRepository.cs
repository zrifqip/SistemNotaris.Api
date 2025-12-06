using SistemNotaris.Api.Contracts.UpdateTrackingAkta;

namespace SistemNotaris.Api.Repositories.TrackingAktaUpdate;

public interface ITrackingAktaUpdateRepository
{
    Task<List<TrackingAktaUpdateResponse>> GetByTrackingIdAsync(Guid id);
    Task<List<Entities.TrackingAktaUpdates>> GetAllAsync();
    void Delete(Entities.TrackingAktaUpdates trackingAktaUpdate);
    void Update(Entities.TrackingAktaUpdates trackingAktaUpdate);
    void Add(Entities.TrackingAktaUpdates trackingAktaUpdate);
}