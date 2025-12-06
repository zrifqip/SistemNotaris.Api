
using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.TrackingAkta.CreateTrackingAkta;

public record CreateTrackingAktaCommand(
    Guid AktaId,
    Guid KaryawanId,
    string DeskripsiAkta
) : ICommand<Guid>;