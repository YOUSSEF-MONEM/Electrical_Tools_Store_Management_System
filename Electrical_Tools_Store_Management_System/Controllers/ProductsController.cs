using ElectricalToolsStore.Application.DTOs.Product;
using ElectricalToolsStore.Application.InterfacesServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ElectricalToolsStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // ══════════════════════════════════════════════════
        //                  Admin and Owner Endpoints
        //              (للأدمن والمالك — محتاج Login)
        // ══════════════════════════════════════════════════
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddProduct([FromBody] CreateProductDto productDto)
        {
            int sellerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var Dto = await _productService.AddProduct(productDto);

            return Ok(Dto);

        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto updateproductDto)
        {
            if (id != updateproductDto.Id)
                return BadRequest("الـ ID غير متطابق");

            //int sellerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var updatedProduct = await _productService.UpdateProduct(updateproductDto );
            return Ok(updatedProduct);
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveProduct(int id)
        {
            bool isRemoved = await _productService.RemoveProduct(id);
            if (!isRemoved)
            {
                return NotFound("المنتج غير موجود");
            }
            return Ok("تم حذف المنتج");
        }

        // GET: api/products/adminorowner?page=1&pageSize=20
        [HttpGet("adminorowner")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllProducts([FromQuery] PaginationRequest request)
        {
            var result = await _productService.GetAllProductsAsync(request);
            return Ok(result);
        }

        // GET: api/products/low-stock
        [HttpGet("low-stock")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetLowStockProducts() // احصل على منتجات منخفضة المخزون
        {
            var result = await _productService.GetLowStockProductsAsync();
            return Ok(result);
        }


        // PATCH: api/products/{id}/activate
        [HttpPatch("{id}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Activate(int id)
        {
            await _productService.ActivateProductAsync(id);
            return NoContent();
        }

        // PATCH: api/products/{id}/deactivate
        [HttpPatch("{id}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deactivate(int id)
        {
            await _productService.DeactivateProductAsync(id);
            return NoContent();
        }

        // PATCH: api/products/{id}/featured
        [HttpPatch("{id}/featured")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetFeatured(int id, [FromBody] bool isFeatured)
        {
            await _productService.SetFeaturedAsync(id, isFeatured);
            return NoContent();
        }

        // PATCH: api/products/{id}/stock/add
        [HttpPatch("{id}/stock/add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddStock(int id, [FromBody] int quantity)
        {
            await _productService.AddStockAsync(id, quantity);
            return NoContent();
        }

        // PATCH: api/products/{id}/video
        // Body: { "videoUrl": "https://youtube.com/..." }
        [HttpPatch("{id}/video")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetVideo(int id, [FromBody] SetProductVideoDto dto)
        {
            await _productService.SetProductVideoAsync(id, dto.VideoUrl);
            return NoContent();
        }

        // DELETE: api/products/{id}/video
        [HttpDelete("{id}/video")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveVideo(int id)
        {
            await _productService.RemoveProductVideoAsync(id);
            return NoContent();
        }



        // ══════════════════════════════════════════════════
        //                  Public Endpoints
        //              (للعميل — مش محتاج Login)
        // ══════════════════════════════════════════════════
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.ViewProductById(id);

            if(product == null) 
                return NotFound("المنتج غير موجود");

            return Ok(product);

        }


        [HttpGet("Active")]
        public async Task<IActionResult> GetActiveProducts([FromQuery] PaginationRequest paginationRequest)
        {
            var products = await _productService.GetActiveProductsAsync(paginationRequest);
            return Ok(products);
        }


        // GET: api/products/featured
        [HttpGet("featured")] //مميزة
        public async Task<IActionResult> GetFeaturedProducts()
        {
            var result = await _productService.GetFeaturedProductsAsync();
            return Ok(result);
        }



        //GET: api/products/category/{categoryId}? page = 1 & pageSize = 20
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId, [FromQuery] PaginationRequest request)
        {
            var result = await _productService.GetByCategoryAsync(categoryId, request);
            return Ok(result);
        }

        // GET: api/products/brand/{brandId}?page=1&pageSize=20
        [HttpGet("brand/{brandId}")]
        public async Task<IActionResult> GetByBrand(int brandId, [FromQuery] PaginationRequest request)
        {
            var result = await _productService.GetByBrandAsync(brandId, request);
            return Ok(result);
        }

        // GET: api/products/search?name=كابل&page=1&pageSize=20
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name, [FromQuery] PaginationRequest request)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("كلمة البحث مطلوبة");

            var result = await _productService.SearchByNameAsync(name, request);
            return Ok(result);
        }



    }
}
