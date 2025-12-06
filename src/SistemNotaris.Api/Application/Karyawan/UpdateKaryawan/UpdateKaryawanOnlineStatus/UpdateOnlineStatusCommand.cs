using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.Karyawan.UpdateKaryawan.UpdateKaryawanOnlineStatus;

public sealed record UpdateOnlineStatusCommand(Guid Id,bool IsOnline) : ICommand;