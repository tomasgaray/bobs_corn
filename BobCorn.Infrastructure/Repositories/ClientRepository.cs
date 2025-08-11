using BobCorn.Domain.Entities;
using BobCorn.Domain.Interfaces;
using BobCorn.Shared.Dto;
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

    public async Task<ProfileDto> GetProfile(string email, CancellationToken cancellationToken)
    {

        var client = await GetByEmail(email, cancellationToken);
        if (client == null) throw new Exception("Client not found");

        var purchases = await _dbContext.Order.Where(x => x.ClientId == client.ClientId).Include(x => x.Lines).ToListAsync();

        var itemIds = purchases.SelectMany(x => x.Lines).GroupBy(x => x.ItemId).Select(x => x.Key).ToList();
        var items = await _dbContext.Item.Where(x => itemIds.Contains(x.ItemId)).ToListAsync();


        var purchaseDetail = purchases.SelectMany(x => x.Lines).GroupBy(x => x.ItemId).Select(x => new ProfilePurchasedLineDto
        {
            ItemId = x.Key,
            Name = "",
            PhotoUrl = "",
            Quantity = x.Sum(c => c.Quantity),
        }).ToList();

        var puchaseDetailWithName = (from pd in purchaseDetail
                                            join i in items on pd.ItemId equals i.ItemId
                                            select new ProfilePurchasedLineDto
                                            {
                                                ItemId = pd.ItemId,
                                                Name = i.Name,
                                                PhotoUrl = i.PhotoUrl,
                                                Quantity = pd.Quantity,
                                            } 
                                            ).ToList();


        var result = new ProfileDto
        {
            ClientId = client.ClientId,
            Email = client.Email,
            Lines = puchaseDetailWithName
        } ;
        return result;
    }
}
