using Bajaj.corporate.Events.Application.Constracts;
using Bajaj.corporate.Events.Application.Service;
using Microsoft.Extensions.DependencyInjection;
namespace Bajaj.corporate.Events.Application;
public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistration(this IServiceCollection services)
    {
        services.AddScoped<UsersService>();
        services.AddScoped<RolesService>();
        services.AddScoped<OrganizationsService>();
        services.AddScoped<DepartmentsService>();
        services.AddScoped<EmployeesService>();
        services.AddScoped<EventCategoriesService>();
        services.AddScoped<VenuesService>();
        services.AddScoped<EventsService>();
        services.AddScoped<EventSessionsService>();
        services.AddScoped<EventRegistrationsService>();
        services.AddScoped<EventFeedbacksService>();
        services.AddScoped(typeof(PaginationSortingService<>));
        services.AddScoped<SecurityService>();
        services.AddScoped<ITokenGenerator,TokenGeneratorService>();

        return services;
    }
}
