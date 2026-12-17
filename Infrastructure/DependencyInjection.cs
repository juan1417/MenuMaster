using Application.Interfaces;
using Application.UserCases;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMenuMasterInfrastructure(
        this IServiceCollection services,
        string? connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddDbContext<MenuMasterDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Configure the PostgreSQL connection string 'MenuMaster' or set MENUMASTER_POSTGRES.");
            }

            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IPasswordHasher<Domain.Entities.Users>, PasswordHasher<Domain.Entities.Users>>();
        services.AddScoped<IUser, UserRepository>();
        services.AddScoped<IMenu, MenuRepository>();
        services.AddScoped<IInventary, InventaryRepository>();
        services.AddScoped<IOrder, OrderRepository>();
        services.AddScoped<ITable, TableRepository>();
        services.AddScoped<IBill, BillRepository>();

        services.AddScoped<IUserUseCase, CaseUser>();
        services.AddScoped<IMenuUseCase, CaseMenu>();
        services.AddScoped<IInventaryUseCase, CaseInventary>();
        services.AddScoped<IOrderUseCase, CaseOrder>();
        services.AddScoped<ITableUseCase, CaseTable>();
        services.AddScoped<IBillUseCase, CaseBill>();

        return services;
    }
}
