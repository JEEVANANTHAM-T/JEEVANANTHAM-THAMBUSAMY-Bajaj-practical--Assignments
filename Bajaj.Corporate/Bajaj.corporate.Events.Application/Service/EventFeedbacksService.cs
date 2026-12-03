using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class EventFeedbacksService
{
    private readonly ICommonRepository<EventFeedback> _repository;
    public EventFeedbacksService(ICommonRepository<EventFeedback> repository) => _repository = repository;
    public Task<List<EventFeedback>> GetAllEventFeedbacksAsync() => _repository.GetAllAsync();
    public Task<EventFeedback?> GetEventFeedbackDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterEventFeedbackAsync(EventFeedback entity) => _repository.AddAsync(entity);

    public Task<int> ModifyEventFeedbackAsync(EventFeedback entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteEventFeedbackAsync(EventFeedback entity) => _repository.DeleteAsync(entity);
}
