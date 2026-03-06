using ElectricalToolsStore.Application.DTOs.Invoice;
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
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoicesController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        // ══ Customer ══════════════════════════════════════

        // GET api/invoices/my?page=1&pageSize=10
        [HttpGet("my")]
        public async Task<IActionResult> GetMyInvoices(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _invoiceService.GetMyInvoicesAsync(GetUserId(), page, pageSize);
            return Ok(result);
        }

        // GET api/invoices/my/5
        [HttpGet("my/{id:int}")]
        public async Task<IActionResult> GetMyInvoiceById(int id)
        {
            var result = await _invoiceService.GetMyInvoiceByIdAsync(GetUserId(), id);
            return Ok(result);
        }

        // ══ Admin ══════════════════════════════════════════

        // POST api/invoices
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceDto dto)
        {
            var result = await _invoiceService.CreateInvoiceAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // GET api/invoices/5
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _invoiceService.GetByIdAsync(id);
            return Ok(result);
        }

        // GET api/invoices/overdue
        [HttpGet("overdue")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetOverdue()
        {
            var result = await _invoiceService.GetOverdueInvoicesAsync();
            return Ok(result);
        }

        // PATCH api/invoices/5/mark-paid
        [HttpPatch("{id:int}/mark-paid")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            await _invoiceService.MarkAsPaidAsync(id);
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
