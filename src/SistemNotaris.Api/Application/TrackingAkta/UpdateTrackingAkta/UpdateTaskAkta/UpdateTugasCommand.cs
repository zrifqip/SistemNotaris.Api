using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.TrackingAkta.UpdateTrackingAkta.UpdateTaskAkta;

public record UpdateTugasCommand(Guid TrackingAktaId, Guid KaryawanId, string TugasSekarang) : ICommand<Guid>;