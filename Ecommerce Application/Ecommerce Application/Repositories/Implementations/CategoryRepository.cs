
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.Application.Data;
using Ecommerce.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ECommerceDbContext _context;

        public CategoryRepository(ECommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        public async Task<Category> AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return category;
        }

        public async Task UpdateAsync(Category category)
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(
            string categoryName,
            int? excludeCategoryId = null)
        {
            return await _context.Categories.AnyAsync(c =>
                c.CategoryName == categoryName &&
                (!excludeCategoryId.HasValue ||
                 c.CategoryId != excludeCategoryId.Value));
        }

        public async Task<bool> HasProductsAsync(int categoryId)
        {
            return await _context.Products
                .AnyAsync(p => p.CategoryId == categoryId);
        }
      
    }
}
