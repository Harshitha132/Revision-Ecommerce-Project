
using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Application.Models;
using Ecommerce.Application.Repositories.Interfaces;
using Ecommerce.Application.Services.Implementations;
using Ecommerce.Application.Services.Interfaces;
using Moq;
using Xunit;

namespace Ecommerce.Application.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IPasswordService> _passwordServiceMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordServiceMock = new Mock<IPasswordService>();

            _authService = new AuthService(
                _userRepositoryMock.Object,
                _passwordServiceMock.Object);
        }

        [Fact]
        public async Task RegisterAsync_WithValidDetails_ShouldRegisterUser()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Harshitha",
                Email = "harshitha@example.com",
                Password = "Password123",
                PhoneNumber = "9876543210"
            };

            _userRepositoryMock
                .Setup(x => x.EmailExistsAsync("harshitha@example.com"))
                .ReturnsAsync(false);

            _passwordServiceMock
                .Setup(x => x.HashPassword("Password123"))
                .Returns("hashed_password");

            // Act
            var result = await _authService.RegisterAsync(registerDto);

            // Assert
            Assert.Equal("Harshitha", result.FullName);
            Assert.Equal("harshitha@example.com", result.Email);
            Assert.Equal("hashed_password", result.PasswordHash);
            Assert.Equal("Customer", result.Role);
            Assert.True(result.IsActive);

            _userRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<User>()), Times.Once);

            _userRepositoryMock.Verify(
                x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_WithExistingEmail_ShouldThrowException()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Harshitha",
                Email = "harshitha@example.com",
                Password = "Password123"
            };

            _userRepositoryMock
                .Setup(x => x.EmailExistsAsync("harshitha@example.com"))
                .ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _authService.RegisterAsync(registerDto));

            _userRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<User>()), Times.Never);

            _userRepositoryMock.Verify(
                x => x.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ShouldReturnUser()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "harshitha@example.com",
                Password = "Password123"
            };

            var user = new User
            {
                FullName = "Harshitha",
                Email = "harshitha@example.com",
                PasswordHash = "hashed_password",
                IsActive = true
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync("harshitha@example.com"))
                .ReturnsAsync(user);

            _passwordServiceMock
                .Setup(x => x.VerifyPassword("hashed_password", "Password123"))
                .Returns(true);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("harshitha@example.com", result.Email);
        }

        [Fact]
        public async Task LoginAsync_WithIncorrectPassword_ShouldReturnNull()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "harshitha@example.com",
                Password = "WrongPassword"
            };

            var user = new User
            {
                Email = "harshitha@example.com",
                PasswordHash = "hashed_password",
                IsActive = true
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync("harshitha@example.com"))
                .ReturnsAsync(user);

            _passwordServiceMock
                .Setup(x => x.VerifyPassword("hashed_password", "WrongPassword"))
                .Returns(false);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task LoginAsync_WithInactiveUser_ShouldReturnNull()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "harshitha@example.com",
                Password = "Password123"
            };

            var user = new User
            {
                Email = "harshitha@example.com",
                PasswordHash = "hashed_password",
                IsActive = false
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync("harshitha@example.com"))
                .ReturnsAsync(user);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.Null(result);

            // Password verification should not happen for inactive users.
            _passwordServiceMock.Verify(
                x => x.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }
    }
}
