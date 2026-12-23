
using Ecommerce.Application.Services.Implementations;
using Xunit;

namespace Ecommerce.Application.Tests.Services
{
    public class PasswordServiceTests
    {
        private readonly PasswordService _passwordService;

        public PasswordServiceTests()
        {
            _passwordService = new PasswordService();
        }

        [Fact]
        public void HashPassword_ShouldReturnHashedPassword()
        {
            // Arrange
            string password = "Test@123";

            // Act
            string hashedPassword =
                _passwordService.HashPassword(password);

            // Assert
            Assert.NotEqual(password, hashedPassword);
            Assert.NotEmpty(hashedPassword);
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
        {
            // Arrange
            string password = "Test@123";
            string hashedPassword =
                _passwordService.HashPassword(password);

            // Act
            bool result = _passwordService.VerifyPassword(
                hashedPassword,
                password
            );

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void VerifyPassword_WithIncorrectPassword_ShouldReturnFalse()
        {
            // Arrange
            string password = "Test@123";
            string wrongPassword = "Wrong@123";

            string hashedPassword =
                _passwordService.HashPassword(password);

            // Act
            bool result = _passwordService.VerifyPassword(
                hashedPassword,
                wrongPassword
            );

            // Assert
            Assert.False(result);
        }
    }
}
