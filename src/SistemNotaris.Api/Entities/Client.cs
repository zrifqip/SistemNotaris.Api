using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Entities;

public sealed class Client : Entity<string>
{
    [Key, MaxLength(16)]
    public string Nik { get; set; }
    [Required, MaxLength(50)]
    public string Nama { get; set; }
    [Required, MaxLength(200)]
    public string Alamat { get; set; }
    [Required, MaxLength(50)]
    public string NoTelfon { get; set; }
    public string? NoRekening { get; set; }
    public string? NamaBank { get; set; } 
    
    private Client(string nik, string nama, string alamat, string noTelfon, string? noRekening = null, string? namaBank = null) 
        : base(nik)
    {
        Nik = nik;
        Nama = nama;
        Alamat = alamat;
        NoTelfon = noTelfon;
        NoRekening = noRekening;
        NamaBank = namaBank;
    }
    private Client() : base(string.Empty)
    {
    }
    public static Client Create(string nik, string nama, string alamat, string noTelfon, string? noRekening = null, string? namaBank = null)
    {
        var client = new Client(nik, nama, alamat, noTelfon, noRekening, namaBank);
        return client;
    }
    
}