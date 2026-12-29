using Cartly.Products.Core.RepositoryContracts;
using Cartly.Products.Infrastructure.DbContext;
using Cartly.Products.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cartly.Products.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "DefaultConnection";

    // Explicit version instead of ServerVersion.AutoDetect so startup and
    // `dotnet ef migrations add` do not need a live database connection.
    private static readonly MySqlServerVersion MySqlVersion = new(new Version(8, 4, 0));

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string 'ConnectionStrings:{ConnectionStringName}' is missing or empty. " +
                "Add it to appsettings.json (or appsettings.Development.json).");
        }

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(connectionString, MySqlVersion));

        services.AddScoped<IProductsRepository, ProductsRepository>();

        return services;
    }
}
