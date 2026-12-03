using eCommerce.Application.Contracts;
using eCommerce.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class InfraStructureExtensions
{
    public static IServiceCollection AddinfrastructureRegistration(this IServiceCollection services)
    {
        services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
        services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        services.AddScoped<ICommonRepository<Cart>, CommonRepository<Cart>>();
        services.AddScoped<ICommonRepository<CartItem>, CommonRepository<CartItem>>();
        services.AddScoped<ICommonQueriesRepository, CommonQueriesRepository>();

        return services;
    }

}
