using BobCorn.Domain.Entities;
using BobCorn.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BobCorn.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly BobCornDbContext _dbContext;
    public ClientRepository(BobCornDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<Client> SignUp(string email, CancellationToken cancellationToken){

        var client = await GetByEmail(email, cancellationToken);
        if (client != null)
        {
            return client;
        }

        var clientToBeAdded = new Client
        {
            Email = email,
        };

        _dbContext.Client.Add(clientToBeAdded);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return clientToBeAdded;
    }

    public async Task<Client?> GetByEmail(string email, CancellationToken cancellationToken)
    {
        return await _dbContext.Client.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }
}
