using ElectricalToolsStore.Application.DTOs.Invoice;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface IInvoiceService
    {
        // Admin
        Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto dto);
        Task<List<InvoiceDto>> GetOverdueInvoicesAsync();
        Task MarkAsPaidAsync(int invoiceId);
        Task<InvoiceDto> GetByIdAsync(int invoiceId);

        // Customer
        Task<PaginatedInvoicesDto> GetMyInvoicesAsync(int userId, int page, int pageSize);
        Task<InvoiceDto> GetMyInvoiceByIdAsync(int userId, int invoiceId);
    }
}
