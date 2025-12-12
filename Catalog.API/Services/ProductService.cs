using Catalog.API.DTOs;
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

        public async Task<Product> GetProductByIdAsync(Guid id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {id} not found.");
            }
            return product;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            if (product.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than zero.");
            }

            product.Id = Guid.NewGuid();
            await _repository.CreateProductAsync(product);
            await _repository.SaveChangesAsync();

            return product;
        }

        public async Task UpdateProductAsync(Product product)
        {
            var existing = await _repository.GetProductByIdAsync(product.Id);
            if (existing == null) throw new KeyNotFoundException($"Product {product.Id} not found");

            // Map updates
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Description = product.Description;
            existing.StockQuantity = product.StockQuantity;
            existing.Discount = product.Discount;
            existing.ImageBase64 = product.ImageBase64;

            _repository.UpdateProduct(existing);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(Guid id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null) throw new KeyNotFoundException($"Product {id} not found");

            _repository.DeleteProduct(product);
            await _repository.SaveChangesAsync();
        }

        public async Task BulkUpdateAsync(BulkUpdateDto dto)
        {
            var products = await _repository.GetProductsByIdsAsync(dto.ProductIds);

            foreach (var p in products)
            {
                if (dto.NewPrice.HasValue) p.Price = dto.NewPrice.Value;
                if (dto.NewDiscount.HasValue) p.Discount = dto.NewDiscount.Value;
                if (dto.NewStock.HasValue) p.StockQuantity = dto.NewStock.Value;

                _repository.UpdateProduct(p);
            }

            await _repository.SaveChangesAsync();
        }


        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _repository.GetAllCategoriesAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category)
        {
            return await _repository.GetProductsByCategoryAsync(category);
        }
    }
}
