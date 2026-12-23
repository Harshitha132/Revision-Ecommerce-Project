
using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Application.Models;
using Ecommerce.Application.Repositories.Interfaces;
using Ecommerce.Application.Services.Interfaces;

namespace Ecommerce.Application.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;

        public AuthService(
            IUserRepository userRepository,
            IPasswordService passwordService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
        }

        public async Task<User> RegisterAsync(RegisterDto registerDto)
        {
            var email = registerDto.Email.Trim().ToLowerInvariant();

            // Check whether email already exists
            bool emailExists =
                await _userRepository.EmailExistsAsync(email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email already registered.");
            }

            // Create new user
            var user = new User
            {
                FullName = registerDto.FullName.Trim(),
                Email = email,
                PhoneNumber = registerDto.PhoneNumber,
                PasswordHash = _passwordService.HashPassword(
                    registerDto.Password),
                Role = "Customer",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Save through repository
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return user;
        }

        public async Task<User?> LoginAsync(LoginDto loginDto)
        {
            var email = loginDto.Email.Trim().ToLowerInvariant();

            // Find user through repository
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null || !user.IsActive)
            {
                return null;
            }

            // Verify password
            bool isPasswordValid =
                _passwordService.VerifyPassword(
                    user.PasswordHash,
                    loginDto.Password);

            if (!isPasswordValid)
            {
                return null;
            }

            return user;
        }
    }
}
