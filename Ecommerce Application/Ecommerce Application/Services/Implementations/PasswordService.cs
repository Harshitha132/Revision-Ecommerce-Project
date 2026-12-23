using Ecommerce.Application.Models;
using Ecommerce.Application.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Application.Services.Implementations
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<User> _passwordHasher = new();

        public string HashPassword(string password)
        {
            var user = new User();

            return _passwordHasher.HashPassword(user, password);
        }

        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            var user = new User();

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                hashedPassword,
                providedPassword
            );

            return result != PasswordVerificationResult.Failed;
        }
    }
}