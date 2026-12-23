
using Ecommerce.Application.Models;
using Ecommerce.Application.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Ecommerce.Application.Tests.Services
{
    public class JwtServiceTests
    {
        private readonly JwtService _jwtService;

        public JwtServiceTests()
        {
            var settings = new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "ThisIsA32CharacterLongSecretKey123",
                ["Jwt:Issuer"] = "ECommerceAPI",
                ["Jwt:Audience"] = "ECommerceClient",
                ["Jwt:ExpiryInMinutes"] = "60"
            };

            IConfiguration configuration =
                new ConfigurationBuilder()
                    .AddInMemoryCollection(settings)
                    .Build();

            _jwtService = new JwtService(configuration);
        }

        private User CreateUser()
        {
            return new User
            {
                UserId = 1,
                FullName = "Test User",
                Email = "test@example.com",
                Role = "Customer"
            };
        }

        [Fact]
        public void GenerateToken_ShouldReturnValidToken()
        {
            // Arrange
            var user = CreateUser();

            // Act
            string token = _jwtService.GenerateToken(user);

            // Assert
            Assert.NotNull(token);
            Assert.NotEmpty(token);

            var handler = new JwtSecurityTokenHandler();
            Assert.True(handler.CanReadToken(token));
        }

        [Fact]
        public void GenerateToken_ShouldContainUserIdClaim()
        {
            // Arrange
            var user = CreateUser();

            // Act
            string token = _jwtService.GenerateToken(user);
            var jwt = new JwtSecurityTokenHandler()
                .ReadJwtToken(token);

            // Assert
            Assert.Equal(
                "1",
                jwt.Claims.First(c =>
                    c.Type == ClaimTypes.NameIdentifier).Value
            );
        }

        [Fact]
        public void GenerateToken_ShouldContainEmailClaim()
        {
            // Arrange
            var user = CreateUser();

            // Act
            string token = _jwtService.GenerateToken(user);
            var jwt = new JwtSecurityTokenHandler()
                .ReadJwtToken(token);

            // Assert
            Assert.Equal(
                "test@example.com",
                jwt.Claims.First(c =>
                    c.Type == ClaimTypes.Email).Value
            );
        }

        [Fact]
        public void GenerateToken_ShouldContainCorrectRole()
        {
            // Arrange
            var user = CreateUser();

            // Act
            string token = _jwtService.GenerateToken(user);
            var jwt = new JwtSecurityTokenHandler()
                .ReadJwtToken(token);

            // Assert
            Assert.Equal(
                "Customer",
                jwt.Claims.First(c =>
                    c.Type == ClaimTypes.Role).Value
            );
        }

        [Fact]
        public void GenerateToken_ShouldHaveExpiration()
        {
            // Arrange
            var user = CreateUser();

            // Act
            string token = _jwtService.GenerateToken(user);
            var jwt = new JwtSecurityTokenHandler()
                .ReadJwtToken(token);

            // Assert
            Assert.True(jwt.ValidTo > DateTime.UtcNow);
            Assert.True(jwt.ValidTo <= DateTime.UtcNow.AddMinutes(61));
        }
    }
}
