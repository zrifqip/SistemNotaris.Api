using MediatR;
using SistemNotaris.Api.Application.Client.AddClient;

namespace SistemNotaris.Api.Endpoint;

public static class ClientEndpoint
{
    public static void MapClientEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/clients", async (CreateClientCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result;
        });
        
    }
}