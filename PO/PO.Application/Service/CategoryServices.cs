
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Application.Service;

public class CategoryServices
{
    private readonly ICommonRepository<Category> _categoryRepository;

    // Constructor Injection
    public CategoryServices(
        ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    // 1. GET ALL CATEGORIES
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    // 2. GET CATEGORY BY ID
    public async Task<Category?> GetCategoryDetailsAsync(int categoryId)
    {
        return await _categoryRepository.GetDetailsAsync(categoryId);
    }

    // 3. INSERT CATEGORY
    public async Task<int> RegisterCategoryAsync(Category category)
    {
        await _categoryRepository.InsertASync(category);
        return await _categoryRepository.SaveChangesAsync();
    }

    // 4. UPDATE CATEGORY
    public async Task<int> ModifyCategoryAsync(Category category)
    {
        await _categoryRepository.UpdateAsync(category);

        return await _categoryRepository.SaveChangesAsync();
    }

    // 5. DELETE CATEGORY
    public async Task<int> DeleteCategoryAsync(Category category)
    {
        await _categoryRepository.DeleteAsync(category);

        return await _categoryRepository.SaveChangesAsync();
    }
}
