using System.ComponentModel.DataAnnotations;
using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Entities.Util;

namespace SistemNotaris.Api.Entities;

public class TrackingAkta : Entity<Guid>
{
    [Required]
    public Guid id { get; set; }
    [Required]
    public Guid AktaId { get; set; }
    [Required]
    public Guid KaryawanId { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }

    [Required] 
    public Status Status { get; set; } = Status.Ongoing;
    [Required, MaxLength(500)]
    public string TugasSekarang { get; set; } = string.Empty;
    [Required]
    public DateTime UpdatedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public ICollection<TrackingAktaUpdates> TrackingAktaUpdates { get; set; } = null!;
    public Karyawan KaryawanSekarang { get; set; } = null!;
    public Akta Akta { get; set; } = null!;
    private TrackingAkta(Guid id,Guid aktaId, Guid karyawanId, string tugasSekarang, Status status, DateTime createdAt, DateTime updatedAt, DateTime? finishedAt)
        : base(id)
    {
        Id = id;
        AktaId = aktaId;
        KaryawanId = karyawanId;
        TugasSekarang = tugasSekarang;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        FinishedAt = finishedAt;
    }
    public TrackingAkta()
        : base(Guid.Empty)
    {
    }
    public static TrackingAkta CreateTrackingAkta(Guid aktaId, Guid karyawanId, string tugasSekarang)
    {
        var status = Status.Ongoing;
        var createdAt = DateTime.UtcNow;
        var updatedAt = DateTime.UtcNow;
        var trackingAkta = new TrackingAkta(
            Guid.NewGuid(),
            aktaId,
            karyawanId,
            tugasSekarang,
            status,
            createdAt,
            updatedAt,
            null
        );
        return trackingAkta;
    }
    public Result<TrackingAkta>  UpdateTrackingAkta(Guid karyawanId, string tugasSekarang)
    {
        TugasSekarang = tugasSekarang;
        KaryawanId = karyawanId;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success(this);
    }

    public Result<TrackingAkta> FinishTrackingAkta(DateTime finishedAt)
    {
        if(Status != Status.Ongoing)
        {
            return Result.Failure<TrackingAkta>(TrackingAktaError.Inactive(Id));
        }
        Status = Status.Finished;
        FinishedAt = finishedAt;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success(this);
    }
    public Result<TrackingAkta> CancelTrackingAkta(string keterangan, DateTime canceledAt)
    {
        if(Status != Status.Ongoing)
        {
            return Result.Failure<TrackingAkta>(TrackingAktaError.Inactive(Id));
        }
        Status = Status.Canceled;
        TugasSekarang = keterangan;
        FinishedAt = canceledAt;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success(this);
    }
}