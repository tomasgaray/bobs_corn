using BobCorn.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BobCorn.Tests;

public static class TestBobCornDbContext
{
    public static BobCornDbContext Create()
    {
        var options = new DbContextOptionsBuilder<BobCornDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new BobCornDbContext(options);

        //Clean all tables before start to prevent issues
        context.Client.RemoveRange(context.Client.ToList());
        context.Item.RemoveRange(context.Item.ToList());
        context.Order.RemoveRange(context.Order.ToList());
        context.OrderLine.RemoveRange(context.OrderLine.ToList());
        context.SaveChanges();

        return context;
    }
}
