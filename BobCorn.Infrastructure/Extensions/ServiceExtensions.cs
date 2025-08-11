using BobCorn.Domain.Entities;
using BobCorn.Domain.Interfaces;
using BobCorn.Handles.Commands;
using BobCorn.Handles.Validations;
using BobCorn.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BobCorn.Infrastructure.Extensions;

public static class ServiceExtensions
{
    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IRepository<Client>, Repository<Client>>();
        services.AddScoped<IRepository<Item>, Repository<Item>>();
        services.AddScoped<IRepository<Order>, Repository<Order>>();
        services.AddScoped<IRepository<OrderLine>, Repository<OrderLine>>();
        services.AddScoped<IClientRepository, ClientRepository>();


        services.AddScoped<IValidator<Client>, ClientValidator>();
        services.AddScoped<IValidator<BuyCornCommand>, BuyCornValidator>();
        services.AddScoped<IValidator<GetProfileCommand>, GetProfileValidator>();        
    }

    public static void AddBobCornDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("sqliteConnection");
        services.AddDbContext<BobCornDbContext>(options =>
            options.UseSqlite(connectionString, b => b.MigrationsAssembly("BobCorn.Infrastructure")));
    }
}
