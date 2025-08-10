using BobCorn.Domain.Entities;
namespace BobCorn.Domain.Interfaces;

public interface IClientRepository
{
    public Task<Client> SignUp(string email, CancellationToken cancellationToken);
}
