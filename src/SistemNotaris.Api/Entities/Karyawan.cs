using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;
using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Contracts.Karyawan;
using SistemNotaris.Api.Entities.Util;

namespace SistemNotaris.Api.Entities;

public class Karyawan : Entity<Guid>
{
    [Key]
    public Guid Id { get; set; }
    [Required, StringLength(16)]
    public string Nama { get; set; }
    [Required, StringLength(200)]
    public string NoTelepon { get; set; }
    [Required]
    public int Record { get; set; } = 0;
    [Required]
    public bool IsOnline { get; set; } = false;
    [Required]
    public DateTime LastOnline  { get; set; } = DateTime.UtcNow;
    public  ICollection<TrackingAkta>? TrackingAkta { get; set; }
    public ICollection<TrackingAktaUpdates>? TrackingAktaUpdates { get; set; }
    private Karyawan(Guid id, string nama, string noTelepon, int record, bool isOnline, DateTime lastOnline) : base(id)
    {
        Id = id;
        Nama = nama;
        NoTelepon = noTelepon;
        Record = record;
        IsOnline = isOnline;
        LastOnline = lastOnline;
    }
    private Karyawan() : base(Guid.Empty){}
    public static Karyawan Create(string nama, string noTelepon)
    {
        var isOnline = false;
        var lastOnline = DateTime.UtcNow;
        var karyawan = new Karyawan(Guid.NewGuid(), nama,noTelepon, 0, isOnline, lastOnline);
        return karyawan;
    }
    public Result<Karyawan> IncrementRecord()
    {
        if (Id == Guid.Empty)
            throw new InvalidOperationException("Karyawan not found.");
        Record++;
        return this;
    }

    public Result<Karyawan> UpdateOnlineStatus(bool isOnline)
    {
        if (Id == Guid.Empty)
            return Result.Failure<Karyawan>(KaryawanError.NotFound(Id));
        if (!isOnline)
        {
            IsOnline = isOnline;
            LastOnline = DateTime.UtcNow;
        }
        else
        {
            IsOnline = isOnline;
        }
        return this;
    }
}