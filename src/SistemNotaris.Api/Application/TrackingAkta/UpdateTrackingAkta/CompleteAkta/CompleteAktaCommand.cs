using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.TrackingAkta.UpdateTrackingAkta.CompleteAkta;

public record CompleteAktaCommand(Guid TrackingAktaId) : ICommand;