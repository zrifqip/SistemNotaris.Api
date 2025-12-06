using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Client;
using SistemNotaris.Api.Repositories.Akta;

namespace SistemNotaris.Api.Application.Akta.DeleteAkta;

internal sealed class DeleteAktaCommandHandler : ICommandHandler<DeleteAktaCommand>
{
    private readonly IAktaRepository _aktaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAktaCommandHandler(
        IAktaRepository aktaRepository,
        IUnitOfWork unitOfWork)
    {
        _aktaRepository = aktaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteAktaCommand request,
        CancellationToken cancellationToken)
    {
        var akta = await _aktaRepository.GetByIdAsync(request.Id);

        if (akta is null)
        {
            return Result.Failure(AktaError.NotFound(request.Id));
        }
        _aktaRepository.Delete(akta);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(request.Id);
    }
}