using SistemNotaris.Api.Abstraction.Messaging;
using SistemNotaris.Api.Contracts.Karyawan;

namespace SistemNotaris.Api.Application.Karyawan.GetKaryawan.SearchKaryawan;

public sealed record SearchKaryawanByNameQuery(string? Name) : IQuery<List<KaryawanResponse>>;