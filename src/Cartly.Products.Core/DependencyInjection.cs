using Cartly.Products.Core.ServiceContracts;
using Cartly.Products.Core.Services;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Cartly.Products.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        var coreAssembly = typeof(DependencyInjection).Assembly;

        // Mapster: load every IRegister in Core, expose an injectable IMapper.
        var mapsterConfig = new TypeAdapterConfig();
        mapsterConfig.Scan(coreAssembly);
        services.AddSingleton(mapsterConfig);
        services.AddScoped<IMapper, ServiceMapper>();

        services.AddValidatorsFromAssembly(coreAssembly);

        services.AddScoped<IProductsService, ProductsService>();

        return services;
    }
}
