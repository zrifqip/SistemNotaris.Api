using SistemNotaris.Api.Application.Client.AddClient;
using SistemNotaris.Api.Application.Akta.CreateAkta;
using SistemNotaris.Api.Application.TrackingAkta.CreateTrackingAkta;
using SistemNotaris.Api.Application.UpdateTrackingAkta.AddUpdateTracking;

namespace SistemNotaris.Api.Contracts.TrackingAkta;

public class CreateTrackingAktaRequest
{
    public CreateClientCommand Client { get; set; }
    public string NamaAkta { get; set; }
    public string DeskripsiPengerjaan { get; set; }
    public Guid KaryawanId { get; set; }
}