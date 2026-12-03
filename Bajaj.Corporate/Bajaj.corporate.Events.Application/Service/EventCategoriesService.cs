using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class EventCategoriesService
{
    private readonly ICommonRepository<EventCategory> _repository;
    public EventCategoriesService(ICommonRepository<EventCategory> repository) => _repository = repository;
    public Task<List<EventCategory>> GetAllEventCategoriesAsync() => _repository.GetAllAsync();
    public Task<EventCategory?> GetEventCategoryDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterEventCategoryAsync(EventCategory entity) => _repository.AddAsync(entity);

    public Task<int> ModifyEventCategoryAsync(EventCategory entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteEventCategoryAsync(EventCategory entity) => _repository.DeleteAsync(entity);
}
