
using Ecommerce.API.DTOs.Product;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;
using Ecommerce.Application.Models;

namespace Ecommerce.API.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // Get all products
        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return products.Select(p => new ProductResponseDto
            {
                ProductId = p.ProductId,
                CategoryId = p.CategoryId,
                ProductName = p.ProductName,
                Description = p.Description,
                Price = p.Price,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                CategoryName = p.Category?.CategoryName
            });
        }

        // Get product by ID
        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                return null;

            return new ProductResponseDto
            {
                ProductId = product.ProductId,
                CategoryId = product.CategoryId,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                CategoryName = product.Category?.CategoryName
            };
        }

        // Create product
        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
        {
            var productName = dto.ProductName.Trim();

            var duplicate = await _productRepository
                .ExistsByNameAsync(productName);

            if (duplicate)
                throw new InvalidOperationException(
                    "A product with this name already exists.");

            var categoryExists = await _productRepository
                .CategoryExistsAsync(dto.CategoryId);

            if (!categoryExists)
                throw new InvalidOperationException(
                    "The selected category does not exist.");

            var product = new Product
            {
                ProductName = productName,
                Description = dto.Description?.Trim(),
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdProduct =
                await _productRepository.AddAsync(product);

            var result = await _productRepository
                .GetByIdAsync(createdProduct.ProductId);

            return new ProductResponseDto
            {
                ProductId = createdProduct.ProductId,
                CategoryId = createdProduct.CategoryId,
                ProductName = createdProduct.ProductName,
                Description = createdProduct.Description,
                Price = createdProduct.Price,
                IsActive = createdProduct.IsActive,
                CreatedAt = createdProduct.CreatedAt,
                CategoryName = result?.Category?.CategoryName
            };
        }

        // Update product
        public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                return false;

            var productName = dto.ProductName.Trim();

            var duplicate = await _productRepository
                .ExistsByNameAsync(productName, id);

            if (duplicate)
                throw new InvalidOperationException(
                    "A product with this name already exists.");

            var categoryExists = await _productRepository
                .CategoryExistsAsync(dto.CategoryId);

            if (!categoryExists)
                throw new InvalidOperationException(
                    "The selected category does not exist.");

            product.ProductName = productName;
            product.Description = dto.Description?.Trim();
            product.Price = dto.Price;
            product.CategoryId = dto.CategoryId;
            product.IsActive = dto.IsActive;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product);

            return true;
        }

        // Delete product
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                return false;

            await _productRepository.DeleteAsync(product);

            return true;
        }
    }
}
