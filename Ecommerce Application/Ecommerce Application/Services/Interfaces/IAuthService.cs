using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Application.Models;

namespace Ecommerce.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(RegisterDto registerDto);

        Task<User?> LoginAsync(LoginDto loginDto);
    }
}