using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Contracts.Karyawan;

public class KaryawanError
{
    public static Error NotFound (Guid id) => new(
        "Karyawan.NotFound",
        $"Karyawan dengan ID '{id}' tidak ditemukan");
    public static Error AlreadyExists (Guid id) => new(
        "Karyawan.AlreadyExists",
        $"Karyawan dengan nama '{id}' sudah ada");

    public static Error InvalidCredentials = new(
        "Karyawan.InvalidCredentials",
        "Kredensial tidak valid");
}