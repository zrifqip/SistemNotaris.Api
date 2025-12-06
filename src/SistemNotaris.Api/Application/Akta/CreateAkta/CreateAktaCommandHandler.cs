using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Client;
using SistemNotaris.Api.Repositories.Akta;
using SistemNotaris.Api.Repositories.Client;

namespace SistemNotaris.Api.Application.Akta.CreateAkta;

internal sealed class CreateAktaCommandHandler : ICommandHandler<CreateAktaCommand, Guid>
{
    private readonly IAktaRepository _aktaRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAktaCommandHandler(
        IAktaRepository aktaRepository,
        IClientRepository clientRepository,
        IUnitOfWork unitOfWork
        )
    {
        _aktaRepository = aktaRepository;
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateAktaCommand request, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(request.Nik);
        if (client is null)
        {
            return Result.Failure<Guid>(ClientError.NotFound(request.Nik));     
        }

        var akta = Entities.Akta.Create(
            
            request.Nik,
            request.NamaAkta
        ); 
        _aktaRepository.Add(akta);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success(akta.Id);
    }
}