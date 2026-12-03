using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class EventRegistrationsService
{
    private readonly ICommonRepository<EventRegistration> _repository;
    public EventRegistrationsService(ICommonRepository<EventRegistration> repository) => _repository = repository;
    public Task<List<EventRegistration>> GetAllEventRegistrationsAsync() => _repository.GetAllAsync();
    public Task<EventRegistration?> GetEventRegistrationDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterEventRegistrationAsync(EventRegistration entity) => _repository.AddAsync(entity);

    public Task<int> ModifyEventRegistrationAsync(EventRegistration entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteEventRegistrationAsync(EventRegistration entity) => _repository.DeleteAsync(entity);
}
