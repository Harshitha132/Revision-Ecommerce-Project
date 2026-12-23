
using Ecommerce.Application.Models;

namespace Ecommerce.Application.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<bool> EmailExistsAsync(string email);

        Task AddAsync(User user);

        Task SaveChangesAsync();
    }
}
