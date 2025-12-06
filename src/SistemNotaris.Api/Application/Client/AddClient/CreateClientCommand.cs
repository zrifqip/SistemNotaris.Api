using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.Client.AddClient;

public sealed record CreateClientCommand(
    string Id,
    string Nama,
    string Alamat,
    string NoTelfon,
    string InfoBank

    ) : ICommand<string>;
