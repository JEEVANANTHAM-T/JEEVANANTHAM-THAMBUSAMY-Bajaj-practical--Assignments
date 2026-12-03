using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class ProductsService
{

    private readonly ICommonRepository<Product> _productRepository;

    public ProductsService(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<Product?> GetProductDetailsAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);
    }

    public async Task<int> RegisterProductAsync(Product product)
    {
        return await _productRepository.AddAsync(product);
    }

}
