using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Repositories.Client;
using SistemNotaris.Api.Contracts.Client;
using SistemNotaris.Api.Repositories.Akta;

namespace SistemNotaris.Api.Application.Client.AddClient;

internal sealed class CreateClientCommandHandler : ICommandHandler<CreateClientCommand,string>
{
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateClientCommandHandler(
        IClientRepository clientRepository,
        IUnitOfWork unitOfWork
        )
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {

        var client = Entities.Client.Create(
            request.Id,
            request.Nama,
            request.Alamat,
            request.NoTelfon,
            request.InfoBank
        );
        _clientRepository.Add(client);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(client.Id);
    }
}
