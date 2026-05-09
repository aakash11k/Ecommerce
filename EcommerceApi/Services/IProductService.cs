using EcommerceApi.Models;

namespace EcommerceApi.Services;

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync();

    Task<Product> AddProductAsync(Product product);
}