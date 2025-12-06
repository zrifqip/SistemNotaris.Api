using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Client;
using SistemNotaris.Api.Repositories.Client;

namespace SistemNotaris.Api.Application.Client.GetClient;

internal sealed class GetClientQueryHandler : IQueryHandler<GetClientQuery, ClientResponse>
{
    private readonly IClientRepository _clientRepository;

    public GetClientQueryHandler(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<Result<ClientResponse>> Handle(GetClientQuery request, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(request.Nik);
        if (client is null)
        {
            return Result.Failure<ClientResponse>(ClientError.NotFound(request.Nik));
        }
        var response = new ClientResponse
        {
            Id = client.Id,
            Nama = client.Nama,
            Alamat = client.Alamat,
            NoTelfon = client.NoTelfon,
            NamaBank = client.NamaBank ?? string.Empty,
            NoRekening = client.NoRekening ?? string.Empty
        };
        return response;
    }
}