using SistemNotaris.Api.Application.Client.AddClient;

namespace SistemNotaris.Api.Contracts.TrackingAkta;

public class TrackingAktaRequest
{
    public CreateClientCommand Client { get; set; }
    public string KaryawanId { get; set; }
    public string AktaName { get; set; }
    public string DeskripsiPengerjaan { get; set; }
}