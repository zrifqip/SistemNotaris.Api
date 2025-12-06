using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.Akta.CreateAkta;

public sealed record CreateAktaCommand(
    string Nik,
    string NamaAkta
) : ICommand<Guid>;
