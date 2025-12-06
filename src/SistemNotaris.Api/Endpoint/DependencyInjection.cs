namespace SistemNotaris.Api.Endpoint;

public static class DependencyInjection
{
    public static void AddEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapKaryawanEndpoints();
    }
}