using ElectricalToolsStore.Application.InterfacesServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ElectricalToolsStore.Controllers
{
    // ✅ Route: api/products/{productId}/images
    // منطقي لأن الصور تابعة للمنتج
    [Route("api/products/{productId:int}/images")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ProductImagesController : ControllerBase
    {
        private readonly IProductImageService _imageService;

        public ProductImagesController(IProductImageService imageService)
        {
            _imageService = imageService;
        }

        // POST api/products/5/images
        [HttpPost]
        public async Task<IActionResult> AddImage(
            int productId,
            IFormFile image,
            [FromQuery] bool isMain = false)
        {
            var result = await _imageService.AddImageAsync(productId, image, isMain);
            return Ok(result);
        }

        // DELETE api/products/5/images/3
        [HttpDelete("{imageId:int}")]
        public async Task<IActionResult> DeleteImage(int productId, int imageId)
        {
            await _imageService.DeleteImageAsync(productId, imageId);
            return NoContent();
        }

        // PATCH api/products/5/images/3/set-main
        [HttpPatch("{imageId:int}/set-main")]
        public async Task<IActionResult> SetMain(int productId, int imageId)
        {
            await _imageService.SetMainImageAsync(productId, imageId);
            return NoContent();
        }

        // PATCH api/products/5/images/reorder
        // Body: [3, 1, 2]  ← ترتيب الـ IDs
        [HttpPatch("reorder")]
        public async Task<IActionResult> Reorder(
            int productId,
            [FromBody] List<int> orderedImageIds)
        {
            await _imageService.ReorderImagesAsync(productId, orderedImageIds);
            return NoContent();
        }
    }
}
