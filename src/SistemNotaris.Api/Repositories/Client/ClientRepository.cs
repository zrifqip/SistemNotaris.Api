namespace SistemNotaris.Api.Repositories.Client;

internal sealed class ClientRepository : Repository<Entities.Client, string>, IClientRepository
{
    public ClientRepository(ApplicationDbContext context) : base(context)
    {
    }
}