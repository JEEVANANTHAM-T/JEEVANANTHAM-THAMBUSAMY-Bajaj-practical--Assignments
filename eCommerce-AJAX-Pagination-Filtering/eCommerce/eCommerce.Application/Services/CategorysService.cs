using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CategorysService
{
    private readonly ICommonRepository<Category> _categorysService;

    public CategorysService(ICommonRepository<Category> categorysService)
    {
        _categorysService = categorysService;
    }

    public async Task<List<Category>> GetAllCategorysAsync()
    {
        return await _categorysService.GetAllAsync();
    }

    public async Task<Category?> GetCategoryDetailsAsync(int id)
    {
        return await _categorysService.GetByIdAsync(id);
    }

    public async Task<int> RegisterCategoryAsync(Category category)
    {
        return await _categorysService.AddAsync(category);
        
    }

}
