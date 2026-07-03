using ProductApi.Models;
using ProductApi.Repositories;

namespace ProductApi.Services;

public class ProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public Task<List<ProductSummaryDto>> GetProductsAsync()
        => _repo.GetProductsAsync();

    public Task<ProductDetailDto?> GetProductDetailAsync(int id)
        => _repo.GetProductDetailAsync(id);
}