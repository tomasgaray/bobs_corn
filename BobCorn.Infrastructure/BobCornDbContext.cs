using BobCorn.Domain.Entities;
using BobCorn.Infrastructure.Mapping;
using Microsoft.EntityFrameworkCore;

namespace BobCorn.Infrastructure;

public class BobCornDbContext : DbContext
{
    public BobCornDbContext(DbContextOptions<BobCornDbContext> options) : base(options)
    {
    }
    public DbSet<Client> Client { get; set; }
    public DbSet<Item> Item { get; set; }
    public DbSet<Order> Order { get; set; }
    public DbSet<OrderLine> OrderLine { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //This is something I learned recently. I used to create a new instance like this: new ClientEfMapping(modelBuilder.Entity<Client>()); for every new mapping
        // new ClientEfMapping(modelBuilder.Entity<Client>());
        Console.Write(typeof(ClientEfMapping).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClientEfMapping).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
