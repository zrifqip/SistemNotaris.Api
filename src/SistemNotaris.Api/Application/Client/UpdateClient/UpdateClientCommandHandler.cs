// namespace SistemNotaris.Api.Application.Client.UpdateClient;
//
// internal sealed class UpdateClientCommandHandler : ICommandHandler<UpdateClientCommand>
// {
//     private readonly IClientRepository _clientRepository;
//     private readonly IUnitOfWork _unitOfWork;
//
//     public UpdateClientCommandHandler(
//         IClientRepository clientRepository,
//         IUnitOfWork unitOfWork)
//     {
//         _clientRepository = clientRepository;
//         _unitOfWork = unitOfWork;
//     }
//
//     public async Task<Result> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
//     {
//         var client = await _clientRepository.GetByIdAsync(request.Id, cancellationToken);
//         if (client == null)
//         {
//             return Result.Failure<string>(ClientError.NotFound);
//         }
//
//         var address = new Alamat(
//             request.Alamat
//         );
//         var bank = new InfoBank(request.NamaBank);
//         var nama = new Nama(request.Nama);
//         var noTelfon = new NoTelfon(request.NoTelfon);
//         try
//         {
//             var result = client.Update(
//                 nama,
//                 address,
//                 noTelfon,
//                 bank
//             );
//
//             if (result.IsFailure)
//             {
//                 return result;
//             }
//
//             _clientRepository.Update(client);
//             await _unitOfWork.SaveChangesAsync(cancellationToken);
//             return Result.Success(client.Id);
//         }
//         catch (Exception)
//         {
//             return Result.Failure<string>(ClientError.AlreadyExist);
//         }
//     }
// }
