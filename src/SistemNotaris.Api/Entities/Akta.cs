using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Entities;

public class Akta : Entity<Guid>
{
    [Key] public Guid Id { get; private set; }
    [Required, MaxLength(50)] public string JenisAkta { get; set; }
    [Required, MaxLength(16)] public string Nik { get; set; }
    public Client Client { get; set; }
    [Required] public DateTime? CreatedAt { get; set; }

    public TrackingAkta TrackingAkta { get; set; } = null!;
    public ICollection<AktaFiles> AktaFiles { get; set; }

    public Akta(Guid id, string jenisAkta, string nik, DateTime? createdAt) : base(id)
    {
        Id = id;
        JenisAkta = jenisAkta;
        Nik = nik;
        CreatedAt = createdAt;
    }

    private Akta() : base(Guid.Empty)
    {
    }

    public static Akta Create(string nik, string jenisAkta)
    {
        var akta = new Akta(Guid.NewGuid(), jenisAkta, nik, DateTime.UtcNow);
        return akta;
    }
    
}