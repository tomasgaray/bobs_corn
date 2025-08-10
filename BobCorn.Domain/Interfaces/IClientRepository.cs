using BobCorn.Domain.Entities;
namespace BobCorn.Domain.Interfaces;

public interface IClientRepository
{
    public Task<Client> CheckIfClientExist(string email, CancellationToken cancellationToken);
}
