namespace SistemNotaris.Api.Repositories.Client;

public interface IClientRepository
{
    Task<Entities.Client?> GetByIdAsync(string id);
    Task<List<Entities.Client>> GetAllAsync();
    void Delete(Entities.Client client);
    void Update(Entities.Client client);
    void Add(Entities.Client client);
}