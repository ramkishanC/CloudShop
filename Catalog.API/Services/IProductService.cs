using Catalog.API.DTOs;
using Catalog.API.Entities;

namespace Catalog.API.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> CreateProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(Guid id);
        Task BulkUpdateAsync(BulkUpdateDto dto);
        Task<IEnumerable<string>> GetCategoriesAsync();
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category);
        Task<Product> GetProductByIdAsync(Guid id);
    }
}
