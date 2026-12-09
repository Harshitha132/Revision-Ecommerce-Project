
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.Application.Data;
using Ecommerce.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ECommerceDbContext _context;

        public ProductRepository(ECommerceDbContext context)
        {
            _context = context;
        }

        // Get all products
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
        }

        // Get product by ID
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        // Add product
        public async Task<Product> AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return product;
        }

        // Update product
        public async Task UpdateAsync(Product product)
        {
            await _context.SaveChangesAsync();
        }

        // Delete product
        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        // Check duplicate product name
        public async Task<bool> ExistsByNameAsync(
            string productName,
            int? excludeProductId = null)
        {
            return await _context.Products.AnyAsync(p =>
                p.ProductName == productName &&
                (!excludeProductId.HasValue ||
                 p.ProductId != excludeProductId.Value));
        }
        public async Task<bool> CategoryExistsAsync(int categoryId)
        {
            return await _context.Categories
                .AnyAsync(c => c.CategoryId == categoryId);
        }
    }
}
