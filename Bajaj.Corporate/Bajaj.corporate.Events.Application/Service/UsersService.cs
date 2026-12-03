using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class UsersService
{
    private readonly ICommonRepository<User> _repository;
    public UsersService(ICommonRepository<User> repository) => _repository = repository;
    public Task<List<User>> GetAllUsersAsync() => _repository.GetAllAsync();
    public Task<User?> GetUserDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public async Task<int> RegisterUserAsync(User entity)
    {
        entity.Password = BCrypt.Net.BCrypt.HashPassword(entity.Password);
        return await _repository.AddAsync(entity);
    }

    public Task<int> ModifyUserAsync(User entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteUserAsync(User entity) => _repository.DeleteAsync(entity);
}
