
using System;
using System.Linq;
using Ecommerce.API.DTOs.Product;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Implementations;
using Ecommerce.Application.Models;
using Moq;

namespace Ecommerce.Application.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockRepository = new Mock<IProductRepository>();
            _productService = new ProductService(_mockRepository.Object);
        }

        // 1. GET ALL PRODUCTS

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(10)]
        public async Task GetAllAsync_ReturnsExpectedProducts(int count)
        {
            // Arrange
            var products = Enumerable.Range(1, count)
                .Select(i => new Product
                {
                    ProductId = i,
                    ProductName = $"Product {i}",
                    Price = 100 * i,
                    CategoryId = 1,
                    Category = new Category
                    {
                        CategoryId = 1,
                        CategoryName = "Electronics"
                    },
                    IsActive = true
                }).ToList();

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(products);

            // Act
            var result = await _productService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(count, result.Count());
        }


        // 2. GET PRODUCT BY ID

        [Theory]
        [InlineData(1, true)]
        [InlineData(999, false)]
        public async Task GetByIdAsync_ReturnsExpectedResult(
            int id, bool exists)
        {
            // Arrange
            Product? product = exists
                ? new Product
                {
                    ProductId = id,
                    ProductName = "Laptop",
                    Price = 55000,
                    CategoryId = 1,
                    Category = new Category
                    {
                        CategoryId = 1,
                        CategoryName = "Electronics"
                    },
                    IsActive = true
                }
                : null;

            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(product);

            // Act
            var result = await _productService.GetByIdAsync(id);

            // Assert
            if (exists)
            {
                Assert.NotNull(result);
                Assert.Equal(id, result.ProductId);
                Assert.Equal("Laptop", result.ProductName);
                Assert.Equal("Electronics", result.CategoryName);
            }
            else
            {
                Assert.Null(result);
            }
        }


        // 3. CREATE PRODUCT

        [Theory]
        [InlineData("valid", false, true)]
        [InlineData("duplicate", true, true)]
        [InlineData("invalid-category", false, false)]
        public async Task CreateAsync_HandlesExpectedCases(
            string scenario,
            bool alreadyExists,
            bool categoryExists)
        {
            // Arrange
            var dto = new CreateProductDto
            {
                ProductName = "Laptop",
                Description = "Test laptop",
                Price = 55000,
                CategoryId = 1
            };

            _mockRepository
                .Setup(r => r.ExistsByNameAsync("Laptop", null))
                .ReturnsAsync(alreadyExists);

            _mockRepository
                .Setup(r => r.CategoryExistsAsync(1))
                .ReturnsAsync(categoryExists);

            var savedProduct = new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Description = "Test laptop",
                Price = 55000,
                CategoryId = 1,
                IsActive = true,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            };

            _mockRepository
                .Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync((Product product) =>
                {
                    product.ProductId = 1;
                    return product;
                });

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(savedProduct);

            // Act and Assert
            if (scenario == "duplicate")
            {
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _productService.CreateAsync(dto));

                _mockRepository.Verify(
                    r => r.AddAsync(It.IsAny<Product>()),
                    Times.Never);
            }
            else if (scenario == "invalid-category")
            {
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _productService.CreateAsync(dto));

                _mockRepository.Verify(
                    r => r.AddAsync(It.IsAny<Product>()),
                    Times.Never);
            }
            else
            {
                var result = await _productService.CreateAsync(dto);

                Assert.NotNull(result);
                Assert.Equal(1, result.ProductId);
                Assert.Equal("Laptop", result.ProductName);
                Assert.Equal(55000, result.Price);
                Assert.Equal("Electronics", result.CategoryName);

                _mockRepository.Verify(
                    r => r.AddAsync(It.IsAny<Product>()),
                    Times.Once);
            }
        }


        // 4. UPDATE PRODUCT

        [Theory]
        [InlineData("valid")]
        [InlineData("not-found")]
        [InlineData("duplicate")]
        [InlineData("invalid-category")]
        public async Task UpdateAsync_HandlesExpectedCases(string scenario)
        {
            // Arrange
            int id = 1;

            var product = new Product
            {
                ProductId = id,
                ProductName = "Laptop",
                Description = "Old description",
                Price = 55000,
                CategoryId = 1,
                IsActive = true
            };

            var dto = new UpdateProductDto
            {
                ProductName = scenario == "duplicate"
                    ? "Smartphone"
                    : "Updated Laptop",
                Description = "Updated description",
                Price = 60000,
                CategoryId = 1,
                IsActive = false
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(
                    scenario == "not-found" ? null : product);

            _mockRepository
                .Setup(r => r.ExistsByNameAsync(
                    dto.ProductName, id))
                .ReturnsAsync(scenario == "duplicate");

            _mockRepository
                .Setup(r => r.CategoryExistsAsync(1))
                .ReturnsAsync(scenario != "invalid-category");

            // Act and Assert
            if (scenario == "not-found")
            {
                var result = await _productService.UpdateAsync(id, dto);

                Assert.False(result);
            }
            else if (scenario == "duplicate")
            {
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _productService.UpdateAsync(id, dto));

                _mockRepository.Verify(
                    r => r.UpdateAsync(It.IsAny<Product>()),
                    Times.Never);
            }
            else if (scenario == "invalid-category")
            {
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _productService.UpdateAsync(id, dto));

                _mockRepository.Verify(
                    r => r.UpdateAsync(It.IsAny<Product>()),
                    Times.Never);
            }
            else
            {
                var result = await _productService.UpdateAsync(id, dto);

                Assert.True(result);
                Assert.Equal("Updated Laptop", product.ProductName);
                Assert.Equal("Updated description", product.Description);
                Assert.Equal(60000, product.Price);
                Assert.False(product.IsActive);

                _mockRepository.Verify(
                    r => r.UpdateAsync(product),
                    Times.Once);
            }
        }


        // 5. DELETE PRODUCT

        [Theory]
        [InlineData(1, true)]
        [InlineData(999, false)]
        public async Task DeleteAsync_ReturnsExpectedResult(
            int id, bool exists)
        {
            // Arrange
            Product? product = exists
                ? new Product
                {
                    ProductId = id,
                    ProductName = "Laptop",
                    Price = 55000,
                    CategoryId = 1
                }
                : null;

            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(product);

            // Act
            var result = await _productService.DeleteAsync(id);

            // Assert
            Assert.Equal(exists, result);

            if (exists)
            {
                _mockRepository.Verify(
                    r => r.DeleteAsync(product!),
                    Times.Once);
            }
            else
            {
                _mockRepository.Verify(
                    r => r.DeleteAsync(It.IsAny<Product>()),
                    Times.Never);
            }
        }
    }
}
