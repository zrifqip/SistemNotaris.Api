namespace SistemNotaris.Api.Repositories.Akta;

internal sealed class AktaRepository : Repository<Entities.Akta, Guid>, IAktaRepository
{
    public AktaRepository(ApplicationDbContext context) : base(context)
    {
    }
}