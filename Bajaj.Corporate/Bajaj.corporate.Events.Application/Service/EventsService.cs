using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class EventsService
{
    private readonly ICommonRepository<Event> _repository;
    public EventsService(ICommonRepository<Event> repository) => _repository = repository;
    public Task<List<Event>> GetAllEventsAsync() => _repository.GetAllAsync();
    public Task<Event?> GetEventDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterEventAsync(Event entity) => _repository.AddAsync(entity);

    public Task<int> ModifyEventAsync(Event entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteEventAsync(Event entity) => _repository.DeleteAsync(entity);
}
