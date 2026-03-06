using ElectricalToolsStore.Application.DTOs.Product;
using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface IProductService
    {
        Task<GetProductDto> AddProduct(CreateProductDto dto );
        Task<bool> RemoveProduct(int id );
        Task<GetProductDto?> ViewProductById(int id);
        Task<GetProductDto?> UpdateProduct(UpdateProductDto updateProductDto);
        Task<PagedResult<GetProductDto>> GetActiveProductsAsync(PaginationRequest request);
        Task<List<GetProductDto>> GetFeaturedProductsAsync();
        Task<PagedResult<GetProductDto>> GetByCategoryAsync(int categoryId, PaginationRequest request);
        Task<PagedResult<GetProductDto>> GetByBrandAsync(int brandId, PaginationRequest request);
        Task<PagedResult<GetProductDto>> SearchByNameAsync(string name, PaginationRequest request);
        Task<PagedResult<GetProductDto>> GetAllProductsAsync(PaginationRequest request);
        Task<List<GetProductDto>> GetLowStockProductsAsync();

        Task SetProductVideoAsync(int productId, string? videoUrl);
        Task RemoveProductVideoAsync(int productId);



        Task AddStockAsync(int id, int quantity);
        Task ActivateProductAsync(int id);
        Task DeactivateProductAsync(int id);
        Task SetFeaturedAsync(int id, bool isFeatured);

    }
}
