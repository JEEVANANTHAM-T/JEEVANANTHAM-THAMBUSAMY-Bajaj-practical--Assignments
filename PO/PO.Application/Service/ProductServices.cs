
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Application.Service;

public class ProductServices
{
    private readonly ICommonRepository<Product> _productRepository;

    public ProductServices(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<Product?> GetProductDetailsAsync(int id)
    {
        return await _productRepository.GetDetailsAsync(id);
    }

    public async Task<int> RegisterProductAsync(Product product)
    {
        await _productRepository.InsertASync(product);
        return await _productRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyProductAsync(Product product)
    {
        await _productRepository.UpdateAsync(product);
        return await _productRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteProductAsync(Product product)
    {
        await _productRepository.DeleteAsync(product);
        return await _productRepository.SaveChangesAsync();
    }
}
