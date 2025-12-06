
using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Karyawan;

namespace SistemNotaris.Api.Application.Karyawan.AddKaryawan;

public record CreateKaryawanCommand(string Nama, string NoTelfon) : ICommand<CreateKaryawanResponse>;