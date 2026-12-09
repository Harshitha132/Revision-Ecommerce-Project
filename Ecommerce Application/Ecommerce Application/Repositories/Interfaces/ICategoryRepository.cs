
using Ecommerce.Application.Models;

namespace Ecommerce.API.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int id);

        Task<Category> AddAsync(Category category);

        Task UpdateAsync(Category category);

        Task DeleteAsync(Category category);

        Task<bool> ExistsByNameAsync(
            string categoryName,
            int? excludeCategoryId = null);

        Task<bool> HasProductsAsync(int categoryId);
    }
}
