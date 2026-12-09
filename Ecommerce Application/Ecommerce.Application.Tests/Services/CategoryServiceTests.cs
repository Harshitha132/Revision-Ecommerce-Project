
using Ecommerce.API.DTOs.Category;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Implementations;
using Ecommerce.Application.Models;
using Moq;

namespace Ecommerce.Application.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _mockRepository;
        private readonly CategoryService _categoryService;

        public CategoryServiceTests()
        {
            _mockRepository = new Mock<ICategoryRepository>();
            _categoryService = new CategoryService(_mockRepository.Object);
        }

        // 1. GET ALL
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(10)]
        public async Task GetAllAsync_ReturnsExpectedCategories(int count)
        {
            var categories = Enumerable.Range(1, count)
                .Select(i => new Category
                {
                    CategoryId = i,
                    CategoryName = $"Category {i}",
                    IsActive = true
                }).ToList();

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(categories);

            var result = await _categoryService.GetAllAsync();

            Assert.Equal(count, result.Count());
        }

        // 2. GET BY ID
        [Theory]
        [InlineData(1, true)]
        [InlineData(999, false)]
        public async Task GetByIdAsync_ReturnsExpectedResult(
            int id, bool exists)
        {
            Category? category = exists
                ? new Category
                {
                    CategoryId = id,
                    CategoryName = "Electronics",
                    IsActive = true
                }
                : null;

            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(category);

            var result = await _categoryService.GetByIdAsync(id);

            if (exists)
            {
                Assert.NotNull(result);
                Assert.Equal(id, result.CategoryId);
            }
            else
            {
                Assert.Null(result);
            }
        }

        // 3. CREATE
        [Theory]
        [InlineData("Electronics", false)]
        [InlineData("Clothing", false)]
        [InlineData("Electronics", true)]
        public async Task CreateAsync_HandlesExpectedCases(
            string name, bool alreadyExists)
        {
            var dto = new CreateCategoryDto
            {
                CategoryName = name,
                Description = "Test category"
            };

            _mockRepository
                .Setup(r => r.ExistsByNameAsync(name, null))
                .ReturnsAsync(alreadyExists);

            _mockRepository
                .Setup(r => r.AddAsync(It.IsAny<Category>()))
                .ReturnsAsync((Category category) =>
                {
                    category.CategoryId = 1;
                    return category;
                });

            if (alreadyExists)
            {
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _categoryService.CreateAsync(dto));

                _mockRepository.Verify(
                    r => r.AddAsync(It.IsAny<Category>()),
                    Times.Never);
            }
            else
            {
                var result = await _categoryService.CreateAsync(dto);

                Assert.NotNull(result);
                Assert.Equal(name, result.CategoryName);

                _mockRepository.Verify(
                    r => r.AddAsync(It.IsAny<Category>()),
                    Times.Once);
            }
        }

        // 4. UPDATE
        [Theory]
        [InlineData("valid", true)]
        [InlineData("not-found", false)]
        [InlineData("duplicate", true)]
        public async Task UpdateAsync_HandlesExpectedCases(
            string scenario, bool categoryExists)
        {
            int id = 1;

            var category = new Category
            {
                CategoryId = id,
                CategoryName = "Electronics",
                IsActive = true
            };

            var dto = new UpdateCategoryDto
            {
                CategoryName = scenario == "duplicate"
                    ? "Clothing"
                    : "Updated Electronics",
                Description = "Updated description",
                IsActive = false
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(categoryExists ? category : null);

            _mockRepository
                .Setup(r => r.ExistsByNameAsync(
                    dto.CategoryName, id))
                .ReturnsAsync(scenario == "duplicate");

            if (scenario == "not-found")
            {
                var result = await _categoryService.UpdateAsync(id, dto);

                Assert.False(result);
            }
            else if (scenario == "duplicate")
            {
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _categoryService.UpdateAsync(id, dto));
            }
            else
            {
                var result = await _categoryService.UpdateAsync(id, dto);

                Assert.True(result);
                Assert.Equal("Updated Electronics", category.CategoryName);
                Assert.False(category.IsActive);

                _mockRepository.Verify(
                    r => r.UpdateAsync(category),
                    Times.Once);
            }
        }

        // 5. DELETE
        [Theory]
        [InlineData("valid", true, false)]
        [InlineData("not-found", false, false)]
        [InlineData("has-products", true, true)]
        public async Task DeleteAsync_HandlesExpectedCases(
            string scenario,
            bool categoryExists,
            bool hasProducts)
        {
            int id = 1;

            var category = new Category
            {
                CategoryId = id,
                CategoryName = "Electronics"
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(categoryExists ? category : null);

            _mockRepository
                .Setup(r => r.HasProductsAsync(id))
                .ReturnsAsync(hasProducts);

            if (scenario == "not-found")
            {
                var result = await _categoryService.DeleteAsync(id);

                Assert.False(result);
            }
            else if (scenario == "has-products")
            {
                await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _categoryService.DeleteAsync(id));
            }
            else
            {
                var result = await _categoryService.DeleteAsync(id);

                Assert.True(result);

                _mockRepository.Verify(
                    r => r.DeleteAsync(category),
                    Times.Once);
            }
        }
    }
}
