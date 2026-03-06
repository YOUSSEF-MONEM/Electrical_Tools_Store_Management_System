using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Application.DTOs.Brand;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Exceptions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.Services
{
    public class BrandService(
        IUnitOfWork _unitOfWork,
        ILogger<BrandService> _logger) : IBrandService
    {
        public async Task<int> CreateBrandAsync(CreateBrandDto dto)
        {
            var brand = Brand.Create(dto.BrandName, dto.Description);
            await _unitOfWork.Brands.AddAsync(brand);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Brand created with ID: {BrandId}", brand.Id);
            return brand.Id;
        }

        public async Task<GetBrandDto?> GetBrandByIdAsync(int id)
        {
            var brand = await _unitOfWork.Brands.ViewByIdAsync(id);
            if (brand is null) return null;
            return MapToDto(brand);
        }

        public async Task<IEnumerable<GetBrandDto>> GetAllBrandsAsync()
        {
            var brands = await _unitOfWork.Brands.ViewAllAsync();
            return brands.Select(MapToDto);
        }

        public async Task<GetBrandDto?> UpdateBrandAsync(UpdateBrandDto dto)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(dto.Id);
            if (brand is null) return null;

            brand.Update(dto.BrandName, dto.Description);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Brand with ID {BrandId} updated", brand.Id);
            return MapToDto(brand);
        }

        public async Task<bool> DeleteBrandAsync(int id)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);
            if (brand is null) return false;

            // ✅ لو فيها products مش هنحذفها
            if (brand.Products.Any())
                throw new DomainException("لا يمكن حذف العلامة التجارية لأنها تحتوي على منتجات");

            await _unitOfWork.Brands.DeleteAsync(brand);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<GetBrandDto>> SearchByNameAsync(string name)
        {
            var brands = await _unitOfWork.Brands.SearchByNameAsync(name);
            return brands.Select(MapToDto);
        }

        private static GetBrandDto MapToDto(Brand b) => new()
        {
            Id = b.Id,
            BrandName = b.BrandName,
            Description = b.Description,
            CreatedAt = b.CreatedAt
        };


    
    }
}
