using System.ComponentModel.DataAnnotations;
using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Entities;

public class TrackingAktaUpdates : Entity<Guid>
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    public Guid TrackingAktaId { get; set; }
    [Required,MaxLength(500)]
    public string DeskripsiPengerjaan { get; set; } = string.Empty;
    [Required,MaxLength(50)]
    public string Status { get; set; } = string.Empty;
    [Required]
    public Guid KaryawanId { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }

    public TrackingAkta TrackingAkta { get; set; }
    public Karyawan Karyawan { get; set; }
    
    private TrackingAktaUpdates(Guid id, Guid trackingAktaId, string deskripsiPengerjaan, string status, Guid karyawanId, DateTime createdAt) : base(id)
    {
        TrackingAktaId = trackingAktaId;
        DeskripsiPengerjaan = deskripsiPengerjaan;
        Status = status;
        KaryawanId = karyawanId;
        CreatedAt = createdAt;
    }
    public TrackingAktaUpdates() : base(Guid.Empty)
    {
    }
    public static TrackingAktaUpdates Create(Guid trackingAktaId, string deskripsiPengerjaan, string status, Guid karyawanId)
    {
        var createdAt = DateTime.UtcNow;
        var trackingAktaUpdates = new TrackingAktaUpdates(Guid.NewGuid(), trackingAktaId, deskripsiPengerjaan, status, karyawanId,createdAt);
        return trackingAktaUpdates;
    }
    
    
    
    
}