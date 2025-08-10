using BobCorn.Domain.Interfaces;
using BobCorn.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BobCorn.Infrastructure.Extensions;

public static class ServiceExtensions
{
    public static void AddServices(this IServiceCollection services)
    {
        services.AddTransient<IOrderRepository, OrderRepository>();
    }

    public static void AddBobCornDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("sqliteConnection");
        services.AddDbContext<BobCornDbContext>(options =>
            options.UseSqlite(connectionString, b => b.MigrationsAssembly("BobCorn.Infrastructure")));
    }
}
