
namespace SistemNotaris.Api.Application.TrackingAkta;

public sealed class TrackingResponse
{
    public Guid Id { get; set; }
    public string NamaAkta { get; set; } = string.Empty;
    public string NamaClient { get; set; } = string.Empty;
    public string NamaKaryawan { get; set; } = string.Empty;
    public string TugasSekarang { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}