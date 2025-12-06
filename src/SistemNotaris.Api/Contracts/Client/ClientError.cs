using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Contracts.Client;

public class ClientError
{
    public static Error NotFound (string nik) => new(
        "ClientsError.NotFound",
        $"Client dengan NIK '{nik}' tidak ditemukan");

    public static Error AlreadyExist = new(
        "ClientsError.AlreadyExists",
        "Client sudah terdaftar");

    public static Error InvalidNik = new(       
        "ClientsError.InvalidNIK",
        "NIK tidak valid");
}