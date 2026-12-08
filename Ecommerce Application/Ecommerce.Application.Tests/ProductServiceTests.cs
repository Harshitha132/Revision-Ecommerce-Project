using Ecommerce.Application.Data;
using Ecommerce.Application.Models;
using Ecommerce.Application.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ecommerce.Application.Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetAllProductsAsync_ShouldReturnAllProducts()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ECommerceDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ECommerceDbContext(options);

            context.Products.Add(new Product
            {
                ProductName = "Laptop",
                Description = "Test Laptop",
                Price = 50000,
                CategoryId = 1
            });

            await context.SaveChangesAsync();

            var service = new ProductService(context);

            // Act
            var result = await service.GetAllProductsAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("Laptop", result[0].ProductName);
            Assert.Equal(50000, result[0].Price);
        }
    }
}