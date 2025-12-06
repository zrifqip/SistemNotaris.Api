// using SistemNotaris.Domain.Akta;
// using SistemNotaris.Api.Abstraction;
// using SistemNotaris.Api.Abstraction.Messaging;
// using SistemNotaris.Api.Repositories.Akta;
//
// namespace SistemNotaris.Api.Application.Akta.UpdateAkta;
//
// internal sealed class UpdateAktaCommandHandler : ICommandHandler<UpdateAktaCommand>
// {
//     private readonly IAktaRepository _aktaRepository;
//     priv
//
//     public UpdateAktaCommandHandler(IAktaRepository aktaRepository)
//     {
//         _aktaRepository = aktaRepository;
//     }
//
//     public async Task<Result> Handle(UpdateAktaCommand request, CancellationToken cancellationToken)
//     {
//         var akta = await _aktaRepository.GetByIdAsync(request.Id);
//         
//         if (akta is null)
//         {
//             return Result.Failure(AktaError.NotFound(request.Id));
//         }
//         
//
//         var result = akta.Update(
//             request.NamaAkta,
//             request.ClientId,
//             request.JenisAkta
//             );
//     }
// }