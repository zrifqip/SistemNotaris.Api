using Microsoft.EntityFrameworkCore;

namespace SistemNotaris.Api.Repositories.Karyawan;


internal sealed class KaryawanRepository: Repository<Entities.Karyawan, Guid>,IKaryawanRepository
{
    public KaryawanRepository(ApplicationDbContext dbContext): base(dbContext)
    {
    }
    public async Task<List<Entities.Karyawan>> SearchByNameAsync(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return await GetAllAsync();
        }
        return await DbContext.Karyawan
            .Where(k => k.Nama.Contains(name))
            .ToListAsync();
    }
}