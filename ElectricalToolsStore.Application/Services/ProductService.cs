using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Application.DTOs.Product;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Exceptions;
using Microsoft.Extensions.Logging;

namespace ElectricalToolsStore.Application.Services
{
    public class ProductService(IUnitOfWork _unitOfWork, ILogger<ProductService> _logger) : IProductService
    {
        // ══════════════════════════════════════════════════
        //                  Admin Methods
        // ══════════════════════════════════════════════════

        public async Task<GetProductDto> AddProduct(CreateProductDto dto)
        {
            var product = Product.Create(
                name: dto.Name,
                description: dto.Description,
                Price: dto.Price,
                stockQuantity: dto.StockQuantity,
                unitOfMeasurement: dto.UnitOfMeasurement,
                categoryId: dto.CategoryId,
                brandId: dto.BrandId,
                barcode: dto.Barcode,
                discountPercentage: dto.DiscountPercentage
            );
            var exists = await _unitOfWork.Products.Exists(dto.Name,dto.BrandId);

            if (exists)
                throw new DomainException("المنتج موجود بالفعل");

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Product created successfully with ID: {ProductId}", product.Id);

            return MapToDto(product);
        }

        public async Task<GetProductDto?> UpdateProduct(UpdateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(dto.Id);
            if (product is null) return null;

            product.Update(
                name: dto.Name,
                description: dto.Description,
                Price: dto.Price,
                unit: dto.Unit,
                categoryId: dto.CategoryId,
                brandId: dto.BrandId,
                discountPercentage: dto.DiscountPercentage
            );

            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Product with ID {ProductId} updated successfully", product.Id);

            return MapToDto(product);
        }

        public async Task<bool> RemoveProduct(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product is null) return false;

            await _unitOfWork.Products.DeleteAsync(product);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResult<GetProductDto>> GetAllProductsAsync(PaginationRequest request)
        {
            var products = await _unitOfWork.Products.ViewAllAsync(request.Page, request.PageSize);
            var total = await _unitOfWork.Products.CountAsync();

            return new PagedResult<GetProductDto>
            {
                Data = products.Select(MapToDto),
                CurrentPage = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }

        public async Task<List<GetProductDto>> GetLowStockProductsAsync()
        {
            var products = await _unitOfWork.Products.GetLowStockProductsAsync();
            return products.Select(MapToDto).ToList();
        }

        public async Task ActivateProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id)
                ?? throw new NotFoundException("المنتج غير موجود"); // ✅ FIX
            product.Activate();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeactivateProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id)
                ?? throw new NotFoundException("المنتج غير موجود"); // ✅ FIX
            product.Deactivate();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task SetFeaturedAsync(int id, bool isFeatured)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id)
                ?? throw new NotFoundException("المنتج غير موجود"); // ✅ FIX
            product.SetFeatured(isFeatured);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AddStockAsync(int id, int quantity)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id)
                ?? throw new NotFoundException("المنتج غير موجود"); // ✅ FIX
            product.AddStock(quantity);
            await _unitOfWork.SaveChangesAsync();
        }

        // ══════════════════════════════════════════════════
        //                  Public Methods
        // ══════════════════════════════════════════════════

        public async Task<GetProductDto?> ViewProductById(int id)
        {
            var product = await _unitOfWork.Products.ViewByIdAsync(id);
            if (product is null) return null;
            return MapToDto(product);
        }

        public async Task<PagedResult<GetProductDto>> GetActiveProductsAsync(PaginationRequest request)
        {
            var products = await _unitOfWork.Products.GetActiveProductsAsync(request.Page, request.PageSize);
            var total = await _unitOfWork.Products.CountActiveAsync();

            return new PagedResult<GetProductDto>
            {
                Data = products.Select(MapToDto),
                CurrentPage = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }

        public async Task<List<GetProductDto>> GetFeaturedProductsAsync()
        {
            var products = await _unitOfWork.Products.GetFeaturedProductsAsync();
            return products.Select(MapToDto).ToList();
        }

        public async Task<PagedResult<GetProductDto>> GetByCategoryAsync(int categoryId, PaginationRequest request)
        {
            var products = await _unitOfWork.Products.GetByCategoryAsync(categoryId, request.Page, request.PageSize);
            var total = await _unitOfWork.Products.CountByCategoryAsync(categoryId);

            return new PagedResult<GetProductDto>
            {
                Data = products.Select(MapToDto),
                CurrentPage = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }

        public async Task<PagedResult<GetProductDto>> GetByBrandAsync(int brandId, PaginationRequest request)
        {
            var products = await _unitOfWork.Products.GetByBrandAsync(brandId, request.Page, request.PageSize);
            var total = await _unitOfWork.Products.CountByBrandAsync(brandId);

            return new PagedResult<GetProductDto>
            {
                Data = products.Select(MapToDto),
                CurrentPage = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }

        public async Task<PagedResult<GetProductDto>> SearchByNameAsync(string name, PaginationRequest request)
        {
            var products = await _unitOfWork.Products.SearchByNameAsync(name, request.Page, request.PageSize);
            var total = await _unitOfWork.Products.CountByNameAsync(name);

            return new PagedResult<GetProductDto>
            {
                Data = products.Select(MapToDto),
                CurrentPage = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }


        // ── Set Video URL ─────────────────────────────────
        public async Task SetProductVideoAsync(int productId, string? videoUrl)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId)
                ?? throw new NotFoundException("Product", productId);

            // ✅ الـ Validation جوه Entity في SetProductVideoURL
            // لو null أو empty = بيحذف الفيديو تلقائياً
            product.SetProductVideoURL(videoUrl);

            await _unitOfWork.SaveChangesAsync();
        }

        // ── Remove Video ──────────────────────────────────
        public async Task RemoveProductVideoAsync(int productId)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId)
                ?? throw new NotFoundException("Product", productId);

            product.RemoveProductVideoURL();

            await _unitOfWork.SaveChangesAsync();
        }

        // ══════════════════════════════════════════════════
        //               Private Helper
        // ══════════════════════════════════════════════════

        // ✅ FIX: Mapping في مكان واحد بس
        private static GetProductDto MapToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            FinalPrice = p.FinalPrice,
            StockQuantity = p.StockQuantity,
            UnitOfMeasurement = p.UnitOfMeasurement,
            CategoryId = p.CategoryId,
            BrandId = p.BrandId,
            Barcode = p.Barcode,
            DiscountPercentage = p.DiscountPercentage,
            IsActive = p.IsActive,
            IsFeatured = p.IsFeatured,
            IsInStock = p.IsInStock,
            IsLowStock = p.IsLowStock
        };
    }
}



//using Azure.Core;
//using Electrical_Tools_Store_Management_System.Core;
//using ElectricalToolsStore.Application.DTOs.Product;
//using ElectricalToolsStore.Application.InterfacesServices;
//using ElectricalToolsStore.Core.Entities;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace ElectricalToolsStore.Infrastructure.Services
//{
//    public class ProductService(IUnitOfWork _unitOfWork, ILogger<ProductService> _logger) : IProductService
//    {
//        public async Task<int> AddProduct(CreateProductDto dto)
//        {
//            var product = Product.Create(
//                name: dto.Name,
//                description: dto.Description,
//                Price: dto.Price,
//                stockQuantity: dto.StockQuantity,
//                unitOfMeasurement: dto.UnitOfMeasurement,
//                categoryId: dto.CategoryId,
//                brandId: dto.BrandId,
//                barcode: dto.Barcode,

//                discountPercentage: dto.DiscountPercentage
//            );

//            await _unitOfWork.Products.AddAsync(product); // Infrastructure Layer
//            await _unitOfWork.SaveChangesAsync();
//            _logger.LogInformation("Product created successfully with ID: {ProductId}", product.Id);

//            return product.Id;
//        }
//        public async Task<bool> RemoveProduct(int id)
//        {
//            var product = await _unitOfWork.Products.GetByIdAsync(id);
//            if (product == null)
//            {
//                return false;
//            }
//            await _unitOfWork.Products.DeleteAsync(product);
//            return true;
//        }

//        public async Task<GetProductDto?> ViewProductById(int id)
//        {
//            var product = await _unitOfWork.Products.ViewByIdAsync(id);
//            if (product == null)
//            {
//                return null;
//            }
//            return new GetProductDto
//            {
//                Id = product.Id,
//                Name = product.Name,
//                Description = product.Description,
//                Price = product.Price,
//                StockQuantity = product.StockQuantity,
//                UnitOfMeasurement = product.UnitOfMeasurement,
//                CategoryId = product.CategoryId,
//                BrandId = product.BrandId,
//                Barcode = product.Barcode,
//                DiscountPercentage = product.DiscountPercentage
//            };
//        }

//        public async Task<GetProductDto?> UpdateProduct(UpdateProductDto dto, int sellerId)
//        {
//            var product = await _unitOfWork.Products.GetByIdAsync(dto.Id);

//            if (product == null)
//            {
//                return null;
//            }
//            product.Update(
//                name: dto.Name,
//                description: dto.Description,
//                Price: dto.Price,
//                unit: dto.Unit,
//                categoryId: dto.CategoryId,
//                brandId: dto.BrandId,
//                discountPercentage: dto.DiscountPercentage
//            );

//            await _unitOfWork.SaveChangesAsync();
//            _logger.LogInformation("Product with ID {ProductId} updated successfully", product.Id); // نلوج اسم ورقم اللي عمل التحديث
//            return new GetProductDto
//            {
//                Id = product.Id,
//                Name = product.Name,
//                Description = product.Description,
//                Price = product.Price,
//                UnitOfMeasurement = product.UnitOfMeasurement,
//                CategoryId = product.CategoryId,
//                BrandId = product.BrandId,
//                DiscountPercentage = product.DiscountPercentage
//            };
//        }

//        public async Task<List<GetProductDto>> GetAllProductsAsync(PaginationRequest request)
//        {
//            var products = await _unitOfWork.Products.ViewAllAsync(request.Page,request.PageSize);
//            var productDtos = products.Select(p => new GetProductDto
//            {
//                Id = p.Id,
//                Name = p.Name,
//                Description = p.Description,
//                Price = p.Price,
//                StockQuantity = p.StockQuantity,
//                UnitOfMeasurement = p.UnitOfMeasurement,
//                CategoryId = p.CategoryId,
//                BrandId = p.BrandId,
//                Barcode = p.Barcode,
//                DiscountPercentage = p.DiscountPercentage
//            }).ToList();
//            return productDtos;
//        }
//        public async Task<List<GetProductDto>> GetLowStockProductsAsync()
//        {
//            var lowStockProducts = await _unitOfWork.Products.GetLowStockProductsAsync();
//            var lowStockProductDtos = lowStockProducts.Select(p => new GetProductDto
//            {
//                Id = p.Id,
//                Name = p.Name,
//                Description = p.Description,
//                Price = p.Price,
//                StockQuantity = p.StockQuantity,
//                UnitOfMeasurement = p.UnitOfMeasurement,
//                CategoryId = p.CategoryId,
//                BrandId = p.BrandId,
//                Barcode = p.Barcode,
//                DiscountPercentage = p.DiscountPercentage
//            }).ToList();
//            return lowStockProductDtos;
//        }

//        public async Task ActivateProductAsync(int id)
//        {
//            var product = await _unitOfWork.Products.GetByIdAsync(id);
//            if (product == null)
//            {
//                throw new Exception("Product not found");
//            }
//            product.Activate();
//            await _unitOfWork.SaveChangesAsync();

//        }
//        public async Task DeactivateProductAsync(int id)
//        {
//            var product = await _unitOfWork.Products.GetByIdAsync(id);
//            if (product == null)
//            {
//                throw new Exception("Product not found");
//            }
//            product.Deactivate();
//            await _unitOfWork.SaveChangesAsync();
//        }
//        public async Task SetFeaturedAsync(int id,bool isFeatured)
//        {
//            var product = await _unitOfWork.Products.GetByIdAsync(id);
//            if (product == null)
//            {
//                throw new Exception("Product not found");
//            }
//            product.SetFeatured(isFeatured);
//            await _unitOfWork.SaveChangesAsync();
//        }
//        public async Task AddStockAsync(int id ,int quantity)
//        {
//            var product = await _unitOfWork.Products.GetByIdAsync(id);
//            if (product == null)
//            {
//                throw new Exception("Product not found");
//            }
//            product.AddStock(quantity);
//            await _unitOfWork.SaveChangesAsync();
//        }



//        /// /////////////////////////////////////////////////////////////////////////////


//        public async Task<List<GetProductDto>> GetActiveProductsAsync(PaginationRequest request)
//        {
//            var activeProducts = await _unitOfWork.Products.GetActiveProductsAsync(request.Page, request.PageSize);
//            var activeProductDtos = activeProducts.Select(p => new GetProductDto
//            {
//                Id = p.Id,
//                Name = p.Name,
//                Description = p.Description,
//                Price = p.Price,
//                StockQuantity = p.StockQuantity,
//                UnitOfMeasurement = p.UnitOfMeasurement,
//                CategoryId = p.CategoryId,
//                BrandId = p.BrandId,
//                Barcode = p.Barcode,
//                DiscountPercentage = p.DiscountPercentage
//            }).ToList();
//            return activeProductDtos;

//        }
//        public async Task<List<GetProductDto>> GetFeaturedProductsAsync()
//        {
//            var activeProducts = await _unitOfWork.Products.GetFeaturedProductsAsync();
//            var activeProductDtos = activeProducts.Select(p => new GetProductDto
//            {
//                Id = p.Id,
//                Name = p.Name,
//                Description = p.Description,
//                Price = p.Price,
//                StockQuantity = p.StockQuantity,
//                UnitOfMeasurement = p.UnitOfMeasurement,
//                CategoryId = p.CategoryId,
//                BrandId = p.BrandId,
//                Barcode = p.Barcode,
//                DiscountPercentage = p.DiscountPercentage
//            }).ToList();
//            return activeProductDtos;

//        }

//        public async Task<List<GetProductDto>> GetByCategoryAsync(int categoryId, PaginationRequest request)
//        {
//            var products = await _unitOfWork.Products.GetByCategoryAsync(categoryId, request.Page, request.PageSize);
//            var productDtos = products.Select(p => new GetProductDto
//            {
//                Id = p.Id,
//                Name = p.Name,
//                Description = p.Description,
//                Price = p.Price,
//                StockQuantity = p.StockQuantity,
//                UnitOfMeasurement = p.UnitOfMeasurement,
//                CategoryId = p.CategoryId,
//                BrandId = p.BrandId,
//                Barcode = p.Barcode,
//                DiscountPercentage = p.DiscountPercentage
//            }).ToList();
//            return productDtos;
//        }
//        public async Task<List<GetProductDto>> GetByBrandAsync(int brandId, PaginationRequest request)
//        {
//            var products = await _unitOfWork.Products.GetByBrandAsync(brandId, request.Page, request.PageSize);
//            var productDtos = products.Select(p => new GetProductDto
//            {
//                Id = p.Id,
//                Name = p.Name,
//                Description = p.Description,
//                Price = p.Price,
//                StockQuantity = p.StockQuantity,
//                UnitOfMeasurement = p.UnitOfMeasurement,
//                CategoryId = p.CategoryId,
//                BrandId = p.BrandId,
//                Barcode = p.Barcode,
//                DiscountPercentage = p.DiscountPercentage
//            }).ToList();
//            return productDtos;
//        }
//        public async Task<List<GetProductDto>> SearchByNameAsync(string name, PaginationRequest request)
//        {
//            var products = await _unitOfWork.Products.SearchByNameAsync(name, request.Page, request.PageSize);
//            var productDtos = products.Select(p => new GetProductDto
//            {
//                Id = p.Id,
//                Name = p.Name,
//                Description = p.Description,
//                Price = p.Price,
//                StockQuantity = p.StockQuantity,
//                UnitOfMeasurement = p.UnitOfMeasurement,
//                CategoryId = p.CategoryId,
//                BrandId = p.BrandId,
//                Barcode = p.Barcode,
//                DiscountPercentage = p.DiscountPercentage
//            }).ToList();
//            return productDtos;
//        }
//    }
//}
