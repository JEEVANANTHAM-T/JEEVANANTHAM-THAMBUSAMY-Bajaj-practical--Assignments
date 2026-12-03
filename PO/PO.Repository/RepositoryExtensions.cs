using Microsoft.Extensions.DependencyInjection;
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Repository;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositoryRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();
        collection.AddScoped<ICommonRepository<Order>, CommonRepository<Order>>();
        collection.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        collection.AddScoped<ICommonRepository<Invoice>, CommonRepository<Invoice>>();
        collection.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
        collection.AddScoped<ICommonRepository<Shipper>, CommonRepository<Shipper>>();
        collection.AddScoped<ICommonRepository<Supplier>, CommonRepository<Supplier>>();
        collection.AddScoped<ICommonRepository<Employee>, CommonRepository<Employee>>();
        collection.AddScoped<ICommonRepository<OrderDetail>, CommonRepository<OrderDetail>>();

        return collection;
    }
}