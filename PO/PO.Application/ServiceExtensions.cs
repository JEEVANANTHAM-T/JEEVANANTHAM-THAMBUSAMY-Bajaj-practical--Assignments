using Microsoft.Extensions.DependencyInjection;
using PO.Application.Service;

namespace PO.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<CustomerServices>();
        collection.AddScoped<CategoryServices>();
        collection.AddScoped<ProductServices>();
        collection.AddScoped<EmployeeServices>();
        collection.AddScoped<InvoiceServices>();
        collection.AddScoped<OrderServices>();
        collection.AddScoped<OrderDetailServices>();
        collection.AddScoped<ShipperServices>();
        collection.AddScoped<SupplierServices>();
        return collection;
    }

}
