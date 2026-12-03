using Bajaj.corporate.Events.Application.Constracts;
using Bajaj.corporate.Events.Domain;
using Microsoft.Extensions.DependencyInjection;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Infrastructure;
public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositoryRegistration(this IServiceCollection services)
    {
        services.AddScoped(typeof(IPaginationSortingRepository<>), typeof(PaginationSortingRepository<>));
        services.AddScoped<ICommonRepository<User>, CommonRepository<User>>();
        services.AddScoped<ICommonRepository<Role>, CommonRepository<Role>>();
        services.AddScoped<ICommonRepository<Organization>, CommonRepository<Organization>>();
        services.AddScoped<ICommonRepository<Department>, CommonRepository<Department>>();
        services.AddScoped<ICommonRepository<Employee>, CommonRepository<Employee>>();
        services.AddScoped<ICommonRepository<EventCategory>, CommonRepository<EventCategory>>();
        services.AddScoped<ICommonRepository<Venue>, CommonRepository<Venue>>();
        services.AddScoped<ICommonRepository<Event>, CommonRepository<Event>>();
        services.AddScoped<ICommonRepository<EventSession>, CommonRepository<EventSession>>();
        services.AddScoped<ICommonRepository<EventRegistration>, CommonRepository<EventRegistration>>();
        services.AddScoped<ICommonRepository<EventFeedback>, CommonRepository<EventFeedback>>();
        services.AddScoped<ISecurityRepository, SecurityRepository>();
        return services;
    }
}
