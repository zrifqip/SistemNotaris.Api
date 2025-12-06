using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.Akta.DeleteAkta;

public record DeleteAktaCommand(Guid Id) : ICommand;
