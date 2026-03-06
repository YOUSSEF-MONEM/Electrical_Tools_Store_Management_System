using ElectricalToolsStore.Application.DTOs.Product;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface IProductImageService
    {
        Task<ProductImageDto> AddImageAsync(int productId, IFormFile image, bool isMain = false);
        Task DeleteImageAsync(int productId, int imageId);
        Task SetMainImageAsync(int productId, int imageId);
        Task ReorderImagesAsync(int productId, List<int> orderedImageIds);
    }
}
