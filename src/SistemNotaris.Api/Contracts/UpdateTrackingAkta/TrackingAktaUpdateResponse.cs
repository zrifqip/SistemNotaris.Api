using SistemNotaris.Api.Contracts.TrackingAkta;

namespace SistemNotaris.Api.Contracts.UpdateTrackingAkta;

public class TrackingAktaUpdateResponse
{
    public Guid Id { get; set; }
    public string Status { get; set; }
    public string NamaKaryawan{ get; set; }
    public string DeskripsiPengerjaan{ get; set; }
    public DateTime createdAt{ get; set; }
}