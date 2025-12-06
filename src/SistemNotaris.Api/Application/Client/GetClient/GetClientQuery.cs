using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.Client.GetClient;

public sealed record GetClientQuery(
    string Nik
) : IQuery<ClientResponse>;