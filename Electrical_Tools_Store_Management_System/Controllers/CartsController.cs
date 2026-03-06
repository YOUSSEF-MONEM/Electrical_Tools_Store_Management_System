using ElectricalToolsStore.Application.DTOs.Cart;
using ElectricalToolsStore.Application.InterfacesServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ElectricalToolsStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartsController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // GET api/carts
        [HttpGet]
        public async Task<IActionResult> GetMyCart()
        {
            var result = await _cartService.GetMyCartAsync(GetUserId());
            return Ok(result);
        }

        // POST api/carts/items
        // Body: { "productId": 5, "quantity": 2 }
        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddCartItemDto dto)
        {
            var result = await _cartService.AddItemAsync(GetUserId(), dto);
            return Ok(result);
        }

        // PATCH api/carts/items/5
        // Body: { "quantity": 3 }
        [HttpPatch("items/{productId:int}")]
        public async Task<IActionResult> UpdateItemQuantity(
            int productId,
            [FromBody] UpdateCartItemDto dto)
        {
            var result = await _cartService.UpdateItemQuantityAsync(GetUserId(), productId, dto);
            return Ok(result);
        }

        // DELETE api/carts/items/5
        [HttpDelete("items/{productId:int}")]
        public async Task<IActionResult> RemoveItem(int productId)
        {
            var result = await _cartService.RemoveItemAsync(GetUserId(), productId);
            return Ok(result);
        }

        // DELETE api/carts
        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(GetUserId());
            return NoContent();
        }

        // ══ Helper ════════════════════════════════════════
        private int GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (claim is null || !int.TryParse(claim, out var id))
                throw new UnauthorizedAccessException("توكن غير صالح");
            return id;
        }
    }
}
