
using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<Karyawan.IKaryawanRepository, Karyawan.KaryawanRepository>();
        services.AddScoped<TrackingAktaUpdate.ITrackingAktaUpdateRepository, TrackingAktaUpdate.TrackingAktaUpdateRepository>();
        services.AddScoped<TrackingAKta.ITrackingAktaRepository,TrackingAKta.TrackingAktaRepository>();
        services.AddScoped<Client.IClientRepository, Client.ClientRepository>();
        services.AddScoped<Akta.IAktaRepository, Akta.AktaRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());
        return services;
    }
}