using ElectricalToolsStore.Application.DTOs.Order;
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
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // ══ Customer Endpoints ════════════════════════════

        // POST api/orders
        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderDto dto)
        {
            var result = await _orderService.PlaceOrderAsync(GetUserId(), dto);
            return CreatedAtAction(nameof(GetMyOrderById),
                new { id = result.Id }, result);
        }

        // GET api/orders/my?page=1&pageSize=10
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _orderService.GetMyOrdersAsync(GetUserId(), page, pageSize);
            return Ok(result);
        }

        // GET api/orders/my/5
        [HttpGet("my/{id:int}")]
        public async Task<IActionResult> GetMyOrderById(int id)
        {
            var result = await _orderService.GetMyOrderByIdAsync(GetUserId(), id);
            return Ok(result);
        }

        // DELETE api/orders/my/5/cancel
        [HttpDelete("my/{id:int}/cancel")]
        public async Task<IActionResult> CancelMyOrder(int id, [FromBody] CancelOrderDto dto)
        {
            await _orderService.CancelMyOrderAsync(GetUserId(), id, dto);
            return Ok(new { message = "تم إلغاء الطلب بنجاح" });
        }

        // ══ Admin Endpoints ═══════════════════════════════

        // GET api/orders?page=1&pageSize=10&status=Pending
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? status = null)
        {
            var result = await _orderService.GetAllOrdersAsync(page, pageSize, status);
            return Ok(result);
        }

        // GET api/orders/5
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var result = await _orderService.GetOrderByIdAsync(id);
            return Ok(result);
        }

        // PATCH api/orders/5/confirm
        [HttpPatch("{id:int}/confirm")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Confirm(int id)
        {
            await _orderService.ConfirmOrderAsync(id);
            return NoContent();
        }

        // PATCH api/orders/5/processing
        [HttpPatch("{id:int}/processing")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> StartProcessing(int id)
        {
            await _orderService.StartProcessingAsync(id);
            return NoContent();
        }

        // PATCH api/orders/5/ship
        [HttpPatch("{id:int}/ship")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Ship(int id)
        {
            await _orderService.ShipOrderAsync(id);
            return NoContent();
        }

        // PATCH api/orders/5/deliver
        [HttpPatch("{id:int}/deliver")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deliver(int id)
        {
            await _orderService.DeliverOrderAsync(id);
            return NoContent();
        }

        // DELETE api/orders/5/cancel
        [HttpDelete("{id:int}/cancel")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CancelOrder(int id, [FromBody] CancelOrderDto dto)
        {
            await _orderService.CancelOrderAsync(id, dto);
            return Ok(new { message = "تم إلغاء الطلب بنجاح" });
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
