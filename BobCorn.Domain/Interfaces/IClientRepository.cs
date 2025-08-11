using BobCorn.Domain.Entities;
using BobCorn.Shared.Dto;
namespace BobCorn.Domain.Interfaces;

public interface IClientRepository
{
    public Task<Client> SignUp(string email, CancellationToken cancellationToken);
    public Task<Client?> GetByEmail(string email, CancellationToken cancellationToken);
    public Task<ProfileDto> GetProfile(string email, CancellationToken cancellationToken);
}
