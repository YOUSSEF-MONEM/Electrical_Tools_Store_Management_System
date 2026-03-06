using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Application.DTOs.Invoice;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IUnitOfWork _uow;

        public InvoiceService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // ── Create Invoice ────────────────────────────────
        public async Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto dto)
        {
            // تحقق إن الـ Order موجودة
            var order = await _uow.Orders.GetOrderWithDetailsAsync(dto.OrderId)
                ?? throw new NotFoundException("Order", dto.OrderId);

            // تحقق إن مفيش فاتورة لنفس الـ Order
            var existing = await _uow.Invoices.GetByOrderIdAsync(dto.OrderId);
            if (existing is not null)
                throw new DomainException("هذا الطلب لديه فاتورة بالفعل");

            var invoiceNumber = await _uow.Invoices.GenerateInvoiceNumberAsync();
            var dueDate = DateTime.UtcNow.AddDays(dto.DueDays);

            var invoice = Invoice.Create(
                orderId: order.Id,
                userId: order.UserId,
                invoiceNumber: invoiceNumber,
                subTotal: order.SubTotal,
                taxPercentage: dto.TaxPercentage,
                discountAmount: dto.DiscountAmount,
                dueDate: dueDate,
                notes: dto.Notes
            );

            await _uow.Invoices.AddAsync(invoice);
            await _uow.SaveChangesAsync();

            return MapToDto(invoice, order.OrderNumber);
        }

        // ── Get Overdue ───────────────────────────────────
        public async Task<List<InvoiceDto>> GetOverdueInvoicesAsync()
        {
            var invoices = await _uow.Invoices.GetOverdueInvoicesAsync();
            return invoices.Select(i => MapToDto(i, i.Order?.OrderNumber ?? "")).ToList();
        }

        // ── Mark As Paid ──────────────────────────────────
        public async Task MarkAsPaidAsync(int invoiceId)
        {
            var invoice = await _uow.Invoices.GetByIdAsync(invoiceId)
                ?? throw new NotFoundException("Invoice", invoiceId);

            invoice.MarkAsPaid();
            await _uow.SaveChangesAsync();
        }

        // ── Get By Id (Admin) ─────────────────────────────
        public async Task<InvoiceDto> GetByIdAsync(int invoiceId)
        {
            var invoice = await _uow.Invoices.GetByIdAsync(invoiceId)
                ?? throw new NotFoundException("Invoice", invoiceId);

            return MapToDto(invoice, invoice.Order?.OrderNumber ?? "");
        }

        // ── Get My Invoices (Customer) ────────────────────
        public async Task<PaginatedInvoicesDto> GetMyInvoicesAsync(int userId, int page, int pageSize)
        {
            var invoices = await _uow.Invoices.GetUserInvoicesAsync(userId, page, pageSize);
            var count = await _uow.Invoices.GetUserInvoicesCountAsync(userId);

            return new PaginatedInvoicesDto
            {
                Invoices = invoices.Select(i => MapToDto(i, i.Order?.OrderNumber ?? "")).ToList(),
                TotalCount = count,
                Page = page,
                PageSize = pageSize
            };
        }

        // ── Get My Invoice By Id (Customer) ──────────────
        public async Task<InvoiceDto> GetMyInvoiceByIdAsync(int userId, int invoiceId)
        {
            var invoice = await _uow.Invoices.GetByIdAsync(invoiceId)
                ?? throw new NotFoundException("Invoice", invoiceId);

            // ✅ Customer مش يشوف فاتورة حد تاني
            if (invoice.UserId != userId)
                throw new UnauthorizedException();

            return MapToDto(invoice, invoice.Order?.OrderNumber ?? "");
        }

        // ══ Mapper ════════════════════════════════════════
        private static InvoiceDto MapToDto(Invoice i, string orderNumber) => new()
        {
            Id = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            OrderId = i.OrderId,
            OrderNumber = orderNumber,
            SubTotal = i.SubTotal,
            TaxAmount = i.TaxAmount,
            DiscountAmount = i.DiscountAmount,
            TotalAmount = i.TotalAmount,
            IsPaid = i.IsPaid,
            IsOverdue = i.IsOverdue,
            DueDate = i.DueDate,
            IssuedAt = i.IssuedAt,
            PaidAt = i.PaidAt,
            Notes = i.Notes
        };
    }
}