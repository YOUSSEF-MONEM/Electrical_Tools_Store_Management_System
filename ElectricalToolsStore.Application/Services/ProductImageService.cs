using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Application.DTOs.Product;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.Services
{
    public class ProductImageService : IProductImageService
    {
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorage;

        public ProductImageService(IUnitOfWork uow, IFileStorageService fileStorage)
        {
            _uow = uow;
            _fileStorage = fileStorage;
        }

        // ── Add Image ─────────────────────────────────────
        public async Task<ProductImageDto> AddImageAsync(int productId, IFormFile image, bool isMain = false)
        {
            var product = await _uow.Products.GetByIdAsync(productId)
                ?? throw new NotFoundException("Product", productId);

            // لو مفيش صور خالص — الأولى بتبقى Main تلقائياً
            if (!product.ProductImages.Any())
                isMain = true;

            // لو هنحطها Main — نشيل الـ Main القديمة
            if (isMain)
            {
                foreach (var old in product.ProductImages.Where(i => i.IsMain))
                    old.UnsetAsMain();
            }

            // رفع الصورة
            var imageUrl = await _fileStorage.SaveFileAsync(image, "uploads/products");

            // إنشاء الـ Entity
            var displayOrder = product.ProductImages.Count;
            var productImage = ProductImage.Create(imageUrl, isMain, displayOrder);

            // ✅ نضيفها عن طريق الـ Product مش مباشرة في الـ DB
            product.AddImage(productImage);
            await _uow.SaveChangesAsync();

            return MapToDto(productImage);
        }

        // ── Delete Image ──────────────────────────────────
        public async Task DeleteImageAsync(int productId, int imageId)
        {
            var product = await _uow.Products.GetByIdAsync(productId)
                ?? throw new NotFoundException("Product", productId);

            var image = product.ProductImages.FirstOrDefault(i => i.Id == imageId)
                ?? throw new NotFoundException("ProductImage", imageId);

            // لو بنحذف الـ Main — نحول الأولى جديها
            if (image.IsMain && product.ProductImages.Count > 1)
            {
                var newMain = product.ProductImages
                    .Where(i => i.Id != imageId)
                    .OrderBy(i => i.DisplayOrder)
                    .First();
                newMain.SetAsMain();
            }

            _fileStorage.DeleteFile(image.ImageURL);
            product.RemoveImage(image);
            await _uow.SaveChangesAsync();
        }

        // ── Set Main Image ────────────────────────────────
        public async Task SetMainImageAsync(int productId, int imageId)
        {
            var product = await _uow.Products.GetByIdAsync(productId)
                ?? throw new NotFoundException("Product", productId);

            var newMain = product.ProductImages.FirstOrDefault(i => i.Id == imageId)
                ?? throw new NotFoundException("ProductImage", imageId);

            // نشيل الـ Main القديمة
            foreach (var old in product.ProductImages.Where(i => i.IsMain))
                old.UnsetAsMain();

            newMain.SetAsMain();
            await _uow.SaveChangesAsync();
        }

        // ── Reorder Images ────────────────────────────────
        // orderedImageIds = [3, 1, 2] يعني الصورة 3 الأول، 1 التاني، 2 التالت
        public async Task ReorderImagesAsync(int productId, List<int> orderedImageIds)
        {
            var product = await _uow.Products.GetByIdAsync(productId)
                ?? throw new NotFoundException("Product", productId);

            if (orderedImageIds.Count != product.ProductImages.Count)
                throw new DomainException("عدد الصور غير مطابق");

            for (int i = 0; i < orderedImageIds.Count; i++)
            {
                var image = product.ProductImages.FirstOrDefault(pi => pi.Id == orderedImageIds[i])
                    ?? throw new NotFoundException("ProductImage", orderedImageIds[i]);

                image.SetDisplayOrder(i);
            }

            await _uow.SaveChangesAsync();
        }

        // ── Mapper ────────────────────────────────────────
        private static ProductImageDto MapToDto(ProductImage img) => new()
        {
            Id = img.Id,
            ImageURL = img.ImageURL,
            IsMain = img.IsMain,
            DisplayOrder = img.DisplayOrder
        };
    }
}
