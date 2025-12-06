using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Karyawan;

namespace SistemNotaris.Api.Application.Karyawan.GetKaryawan.GetKaryawanById;

public record GetKaryawanQuery(Guid IdKaryawan) : IQuery<KaryawanResponse>;
