namespace SistemNotaris.Api.Contracts.Karyawan;

public sealed class KaryawanResponse
{
    public Guid Id { get; init; }
    public string Nama { get; init; }
    public string NoTelfon { get; init; }
    public int Record { get; init; }
    public string TerakhirOnline { get; init; }
    public string IsOnline { get; init; }

}