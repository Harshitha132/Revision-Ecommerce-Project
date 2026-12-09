
using Ecommerce.API.DTOs.Category;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;
using Ecommerce.Application.Models;

namespace Ecommerce.API.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // Get all categories
        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories.Select(c => new CategoryResponseDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
            });
        }

        // Get category by ID
        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
                return null;

            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt
            };
        }

        // Create category
        public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
        {
            var categoryName = dto.CategoryName.Trim();

            var exists = await _categoryRepository
                .ExistsByNameAsync(categoryName);

            if (exists)
            {
                throw new InvalidOperationException(
                    "A category with this name already exists.");
            }

            var category = new Category
            {
                CategoryName = categoryName,
                Description = dto.Description?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdCategory =
                await _categoryRepository.AddAsync(category);

            return new CategoryResponseDto
            {
                CategoryId = createdCategory.CategoryId,
                CategoryName = createdCategory.CategoryName,
                Description = createdCategory.Description,
                IsActive = createdCategory.IsActive,
                CreatedAt = createdCategory.CreatedAt
            };
        }

        // Update category
        public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
                return false;

            var categoryName = dto.CategoryName.Trim();

            var exists = await _categoryRepository
                .ExistsByNameAsync(categoryName, id);

            if (exists)
            {
                throw new InvalidOperationException(
                    "A category with this name already exists.");
            }

            category.CategoryName = categoryName;
            category.Description = dto.Description?.Trim();
            category.IsActive = dto.IsActive;

            await _categoryRepository.UpdateAsync(category);

            return true;
        }

        // Delete category
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
                return false;

            var hasProducts =
                await _categoryRepository.HasProductsAsync(id);

            if (hasProducts)
            {
                throw new InvalidOperationException(
                    "Cannot delete this category because products are associated with it.");
            }

            await _categoryRepository.DeleteAsync(category);

            return true;
        }
    }
}
