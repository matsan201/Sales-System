using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Application.Auth;
using SalesSystem.Application.Categories;
using SalesSystem.Application.Interfaces;
using SalesSystem.Application.Products;
using SalesSystem.Application.Roles;
using SalesSystem.Application.Sales;
using SalesSystem.Application.Users;
using SalesSystem.Infrastructure.Persistence;
using SalesSystem.Infrastructure.Persistence.Repositories;
using SalesSystem.Infrastructure.Printing;
using SalesSystem.Infrastructure.Security;

namespace SalesSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            }));
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<UserService>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<RolePermissionService>();
        services.AddSingleton<ICurrentUserService, CurrentUserService>();
        services.AddScoped<PermissionGuard>();
        services.AddScoped<AuthService>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<CategoryService>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ProductService>();
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddSingleton(new BarcodeParserOptions());
        services.AddScoped<BarcodeParserService>();
        services.AddScoped<SaleService>();
        services.AddSingleton(new ReceiptPrinterOptions());
        services.AddScoped<ReceiptService>();
        services.AddScoped<IReceiptPrinterService, EscPosReceiptPrinterService>();
        
        return services;
    }
}