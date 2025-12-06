
using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Contracts.Client;

public class AktaError
{
    public static Error NotFound (Guid id) => new(
        "Akta.NotFound",
        $"Akta dengan ID '{id}' tidak ditemukan"
    );

    public static Error InvalidAktaType = new(
        "Akta.InvalidAktaType",
        "Tipe akta tidak valid"
    );
}