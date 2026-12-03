using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class VenuesService
{
    private readonly ICommonRepository<Venue> _repository;
    public VenuesService(ICommonRepository<Venue> repository) => _repository = repository;
    public Task<List<Venue>> GetAllVenuesAsync() => _repository.GetAllAsync();
    public Task<Venue?> GetVenueDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterVenueAsync(Venue entity) => _repository.AddAsync(entity);

    public Task<int> ModifyVenueAsync(Venue entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteVenueAsync(Venue entity) => _repository.DeleteAsync(entity);
}
