using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.TrackingAkta.GetAllTrackingAkta;

public sealed record GetTrackingAktaQuery(
    string? Status = null,
    string? ClientName = null,
    string? AktaName = null,
    string SortByDate = "ASC"
    ) : IQuery<List<TrackingResponse>>;
