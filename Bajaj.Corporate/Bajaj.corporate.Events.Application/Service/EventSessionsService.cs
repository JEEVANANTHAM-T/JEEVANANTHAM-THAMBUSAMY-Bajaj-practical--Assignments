using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class EventSessionsService
{
    private readonly ICommonRepository<EventSession> _repository;
    public EventSessionsService(ICommonRepository<EventSession> repository) => _repository = repository;
    public Task<List<EventSession>> GetAllEventSessionsAsync() => _repository.GetAllAsync();
    public Task<EventSession?> GetEventSessionDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterEventSessionAsync(EventSession entity) => _repository.AddAsync(entity);

    public Task<int> ModifyEventSessionAsync(EventSession entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteEventSessionAsync(EventSession entity) => _repository.DeleteAsync(entity);
}
