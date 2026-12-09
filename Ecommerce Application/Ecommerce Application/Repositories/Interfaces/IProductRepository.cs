
using Ecommerce.Application.Models;

namespace Ecommerce.API.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<Product> AddAsync(Product product);

        Task UpdateAsync(Product product);

        Task DeleteAsync(Product product);

        Task<bool> ExistsByNameAsync(
            string productName,
            int? excludeProductId = null);

        Task<bool> CategoryExistsAsync(int categoryId);
    }
}
