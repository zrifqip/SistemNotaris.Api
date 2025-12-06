namespace SistemNotaris.Api.Repositories.Akta;

public interface IAktaRepository
{
    Task<Entities.Akta?> GetByIdAsync(Guid id);
    Task<List<Entities.Akta>> GetAllAsync();
    void Delete(Entities.Akta akta);
    void Update(Entities.Akta akta);
    void Add(Entities.Akta akta);
}