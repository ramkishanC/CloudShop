using Catalog.API.Entities;

namespace Catalog.API.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<Product?> GetProductByIdAsync(Guid id);
        Task CreateProductAsync(Product product);
        Task<IEnumerable<Product>> GetProductsByIdsAsync(List<Guid> ids);
        void UpdateProduct(Product product); // EF Core Update is synchronous
        void DeleteProduct(Product product); // EF Core Remove is synchronous
        Task<bool> SaveChangesAsync();
    }
}
