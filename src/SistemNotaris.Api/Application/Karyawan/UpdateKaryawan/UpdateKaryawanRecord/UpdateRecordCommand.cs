using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.Karyawan.UpdateKaryawan.UpdateKaryawanRecord;

public sealed record UpdateRecordCommand(Guid Id) : ICommand;