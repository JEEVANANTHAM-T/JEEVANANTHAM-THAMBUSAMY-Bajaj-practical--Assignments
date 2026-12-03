using eCommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistration(this IServiceCollection collection)
    {
        collection.AddScoped<ProductsService>();
        collection.AddScoped<CategorysService>();
        collection.AddScoped<CartsService>();
        collection.AddScoped<CartItemsService>();
        collection.AddScoped<CommonQueriesService>();
        return collection;
    }
}
