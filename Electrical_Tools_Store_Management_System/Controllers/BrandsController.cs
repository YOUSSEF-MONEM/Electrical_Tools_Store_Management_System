using ElectricalToolsStore.Application.DTOs.Brand;
using ElectricalToolsStore.Application.InterfacesServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectricalToolsStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        // ══════════════════════════════════════════════════
        //                  Public Endpoints
        // ══════════════════════════════════════════════════

        // GET: api/brands
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _brandService.GetAllBrandsAsync();
            return Ok(brands);
        }

        // GET: api/brands/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var brand = await _brandService.GetBrandByIdAsync(id);
            if (brand is null)
                return NotFound("العلامة التجارية غير موجودة");
            return Ok(brand);
        }

        // GET: api/brands/search?name=فينوم
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("كلمة البحث مطلوبة");

            var result = await _brandService.SearchByNameAsync(name);
            return Ok(result);
        }

        // ══════════════════════════════════════════════════
        //                  Admin Endpoints
        // ══════════════════════════════════════════════════

        // POST: api/brands
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateBrandDto dto)
        {
            var brandId = await _brandService.CreateBrandAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = brandId }, new { id = brandId });
        }

        // PUT: api/brands/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBrandDto dto)
        {
            if (id != dto.Id)
                return BadRequest("الـ ID غير متطابق");

            var updated = await _brandService.UpdateBrandAsync(dto);
            if (updated is null)
                return NotFound("العلامة التجارية غير موجودة");

            return Ok(updated);
        }



        // DELETE: api/brands/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _brandService.DeleteBrandAsync(id);
            if (!deleted)
                return NotFound("العلامة التجارية غير موجودة");

            return NoContent();
        }
    }
}
