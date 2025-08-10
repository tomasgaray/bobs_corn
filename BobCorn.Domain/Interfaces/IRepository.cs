namespace BobCorn.Domain.Interfaces;

public interface IRepository<T>
{
    public Task<List<T>> GetAll(CancellationToken cancellationToken);
    public Task<T?> GetById(Guid id, CancellationToken cancellationToken);
    public Task Add(T entity, CancellationToken cancellationToken);
    public Task Update(T entity, CancellationToken cancellationToken);
}
