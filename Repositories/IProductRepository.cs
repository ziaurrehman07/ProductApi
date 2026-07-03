using ProductApi.Models;

namespace ProductApi.Repositories;

public interface IProductRepository
{
    Task<List<ProductSummaryDto>> GetProductsAsync();
    Task<ProductDetailDto?> GetProductDetailAsync(int id);
}