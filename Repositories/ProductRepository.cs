using ProductApi.Models;

namespace ProductApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly List<ProductDetailDto> _products = new()
    {
        new ProductDetailDto
        {
            Id=0,
            Title="Bananas",
            Summary="Fresh bananas",
            Description="Rich in potassium",
            Price="$0.59/lb",
            ImageUrl="https://www.meijer.com/content/dam/meijer/product/0000/00/0040/11/0000000040112_3_A1C1_0200.jpg"
        },
        new ProductDetailDto
        {
            Id=1,
            Title="Apples",
            Summary="Fresh apples",
            Description="Rich in fiber",
            Price="$1.29/lb",
            ImageUrl="https://www.meijer.com/content/dam/meijer/product/0000/00/0041/31/0000000041317_1_A1C1_0200.jpg"
        },
        new ProductDetailDto
        {
            Id=2,
            Title="Corn",
            Summary="Fresh corn",
            Description="Good through 07/08/2026",
            Price="$0.69/ea",
            ImageUrl="https://www.meijer.com/content/dam/meijer/product/0000/00/0040/78/0000000040785_1_A1C1_0200.png"
        },
         new ProductDetailDto
        {
            Id=3,
            Title="Spinach",
            Summary="Fresh spinach",
            Description="Good through 07/08/2026",
            Price="$0.69/ea",
            ImageUrl="https://www.meijer.com/content/dam/meijer/product/0000/00/0040/90/0000000040907_0_A1C1_0200.jpg"
        }
    };

    public Task<List<ProductSummaryDto>> GetProductsAsync()
    {
        var products = _products.Select(p => new ProductSummaryDto
        {
            Id = p.Id,
            Title = p.Title,
            Summary = p.Summary,
            ImageUrl = p.ImageUrl
        }).ToList();

        return Task.FromResult(products);
    }

    public Task<ProductDetailDto?> GetProductDetailAsync(int id)
    {
        return Task.FromResult(_products.FirstOrDefault(x => x.Id == id));
    }
}