using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Contracts.TrackingAkta;

internal class TrackingAktaError
{

    public static Error NotFound(Guid id) => new(
        "TrackingAkta.NotFound",
        $"Tracking Akta dengan ID '{id}' tidak ditemukan."
    );
    public static Error Inactive(Guid id) => new(
        "TrackingAkta.Inactive",
        $"Tracking Akta dengan ID '{id}' tidak aktif."
    );
    
    
}