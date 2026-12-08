using Ecommerce.Application.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ecommerce.Application.Tests
{
    public class ECommerceDbContextTests
    {
        [Fact]
        public void DbContext_ShouldContainAllRequiredTables()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ECommerceDbContext>()
                .UseInMemoryDatabase(databaseName: "ECommerceTestDB")
                .Options;

            // Act
            using var context = new ECommerceDbContext(options);

            // Assert
            Assert.NotNull(context.Users);
            Assert.NotNull(context.Categories);
            Assert.NotNull(context.Products);
            Assert.NotNull(context.Carts);
            Assert.NotNull(context.CartItems);
            Assert.NotNull(context.Orders);
            Assert.NotNull(context.OrderItems);
            Assert.NotNull(context.Payments);
            Assert.NotNull(context.Inventories);
        }
    }
}