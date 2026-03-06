using ElectricalToolsStore.Application.DTOs.Category;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface ICategoryService
    {
        Task<int> CreateCategoryAsync(CreateCategoryDto dto);
        Task<GetCategoryDto?> GetCategoryByIdAsync(int id);
        Task<IEnumerable<GetCategoryDto>> GetAllCategoriesAsync();
        Task<IEnumerable<GetCategoryDto>> GetRootCategoriesAsync();
        Task<IEnumerable<GetCategoryDto>> GetSubCategoriesAsync(int parentId);
        Task<IEnumerable<GetCategoryDto>> SearchByNameAsync(string name);
        Task<GetCategoryDto?> UpdateCategoryAsync(UpdateCategoryDto dto);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
