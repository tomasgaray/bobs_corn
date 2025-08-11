using BobCorn.Domain.Entities;
namespace BobCorn.Domain.Interfaces;

public interface IClientRepository
{
    public Task<Client> SignUp(string email, CancellationToken cancellationToken);
    public Task<Client?> GetByEmail(string email, CancellationToken cancellationToken);
}
