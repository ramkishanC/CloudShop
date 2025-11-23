using Catalog.API.Entities;
using Catalog.API.Repositories;

namespace Catalog.API.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _repository.GetProductsAsync();
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            if (product.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than zero.");
            }

            product.Id = Guid.NewGuid(); // Service decides the ID
            await _repository.CreateProductAsync(product);
            await _repository.SaveChangesAsync();

            return product;
        }
    }
}
