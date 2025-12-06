namespace SistemNotaris.Api.Abstraction;

public abstract class Entity<T>
{
    protected Entity(T id)
    {
        Id = id;
    }

    public T Id { get; init; }
}