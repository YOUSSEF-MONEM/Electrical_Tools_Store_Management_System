using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Application.DTOs.Category;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Exceptions;
using Microsoft.Extensions.Logging;

namespace ElectricalToolsStore.Application.Services
{
    public class CategoryService(
        IUnitOfWork _unitOfWork,
        ILogger<CategoryService> _logger) : ICategoryService
    {
        public async Task<int> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var category = Category.Create(
                dto.CategoryName,
                dto.CategoryDescription,
                dto.ParentCategoryId
            );
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Category created with ID: {CategoryId}", category.Id);
            return category.Id;
        }

        public async Task<GetCategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdWithSubCategoriesAsync(id);
            if (category is null) return null;
            return MapToDto(category);
        }

        public async Task<IEnumerable<GetCategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllWithSubCategoriesAsync();
            return categories.Select(MapToDto);
        }

        // ✅ الـ root categories بس — اللي مالهاش parent
        public async Task<IEnumerable<GetCategoryDto>> GetRootCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories.GetRootCategoriesAsync();
            return categories.Select(MapToDto);
        }

        public async Task<IEnumerable<GetCategoryDto>> GetSubCategoriesAsync(int parentId)
        {
            var categories = await _unitOfWork.Categories.GetSubCategoriesAsync(parentId);
            return categories.Select(MapToDto);
        }

        public async Task<IEnumerable<GetCategoryDto>> SearchByNameAsync(string name)
        {
            var categories = await _unitOfWork.Categories.SearchByNameAsync(name);
            return categories.Select(MapToDto);
        }

        public async Task<GetCategoryDto?> UpdateCategoryAsync(UpdateCategoryDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(dto.Id);
            if (category is null) return null;

            category.Update(dto.CategoryName, dto.CategoryDescription, dto.ParentCategoryId);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Category with ID {CategoryId} updated", category.Id);
            return MapToDto(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdWithSubCategoriesAsync(id);
            if (category is null) return false;

            // ✅ منحذفش لو فيها subcategories أو products
            if (category.SubCategories.Any())
                throw new DomainException("لا يمكن حذف التصنيف لأنه يحتوي على تصنيفات فرعية");

            if (category.Products.Any())
                throw new DomainException("لا يمكن حذف التصنيف لأنه يحتوي على منتجات");

            await _unitOfWork.Categories.DeleteAsync(category);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static GetCategoryDto MapToDto(Category c) => new()
        {
            Id = c.Id,
            CategoryName = c.CategoryName,
            CategoryDescription = c.CategoryDescription,
            ParentCategoryId = c.ParentCategoryId,
            ParentCategoryName = c.ParentCategory?.CategoryName,
            CreatedAt = c.CreatedAt,
            SubCategories = c.SubCategories.Select(MapToDto).ToList()
        };
    }
}