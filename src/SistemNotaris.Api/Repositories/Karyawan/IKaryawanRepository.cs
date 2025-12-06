namespace SistemNotaris.Api.Repositories.Karyawan;

public interface IKaryawanRepository
{
    Task<Entities.Karyawan?> GetByIdAsync(Guid id);
    Task<List<Entities.Karyawan>> GetAllAsync();
    Task<List<Entities.Karyawan>> SearchByNameAsync(string? name);

    void Delete(Entities.Karyawan karyawan);
    void Update(Entities.Karyawan karyawan);
    void Add(Entities.Karyawan karyawan);
}