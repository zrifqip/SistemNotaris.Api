using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Contracts.UpdateTrackingAkta;

namespace SistemNotaris.Api.Application.UpdateTrackingAkta.GetUpdateTracking;

public record GetUpdateTrackingQuery(Guid TrackingId): IQuery<TrackingAktaResponse>;