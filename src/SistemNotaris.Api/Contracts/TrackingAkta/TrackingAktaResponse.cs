using SistemNotaris.Api.Contracts.UpdateTrackingAkta;
using SistemNotaris.Api.Application.Client.AddClient;

namespace SistemNotaris.Api.Contracts.TrackingAkta;

public class TrackingAktaResponse
{
    public Guid Id { get; set; }
    public string Status { get; set; }
    public string NamaKaryawan{ get; set; }
    public string NamaClient{ get; set; }
    public string NamaAkta{ get; set; }
    public string DeskripsiPengerjaan{ get; set; }
    public DateTime createdAt{ get; set; }
    public List<TrackingAktaUpdateResponse> Updates { get; set; } = new();

}