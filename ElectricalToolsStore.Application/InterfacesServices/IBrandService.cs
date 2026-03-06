using ElectricalToolsStore.Application.DTOs.Brand;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface IBrandService
    {
        Task<int> CreateBrandAsync(CreateBrandDto dto);
        Task<GetBrandDto?> GetBrandByIdAsync(int id);
        Task<IEnumerable<GetBrandDto>> SearchByNameAsync(string name);
        Task<IEnumerable<GetBrandDto>> GetAllBrandsAsync();
        Task<GetBrandDto?> UpdateBrandAsync(UpdateBrandDto dto);
        Task<bool> DeleteBrandAsync(int id);
    }
}
