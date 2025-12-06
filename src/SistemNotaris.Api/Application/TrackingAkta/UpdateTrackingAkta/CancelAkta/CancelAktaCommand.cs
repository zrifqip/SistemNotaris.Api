using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.TrackingAkta.UpdateTrackingAkta.CancelAkta;

public sealed record CancelAktaCommand(Guid TrackingId,string Keterangan) : ICommand<Guid>;