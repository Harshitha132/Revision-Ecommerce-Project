using Ecommerce.Application.Models;

namespace Ecommerce.Application.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}