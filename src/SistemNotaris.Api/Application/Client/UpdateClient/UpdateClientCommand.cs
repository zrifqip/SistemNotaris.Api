using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.Client.UpdateClient;

public sealed record UpdateClientCommand(
    string Id,
    string Nama,
    string Alamat,
    string NoTelfon,
    string NamaBank
    ) : ICommand;
