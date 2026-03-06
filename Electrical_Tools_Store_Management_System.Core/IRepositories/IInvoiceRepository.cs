using Electrical_Tools_Store_Management_System.Core.IRepository;
using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.IRepositories
{
    public interface IInvoiceRepository : IBaseRepository<Invoice>
    {
        Task<Invoice?> GetByOrderIdAsync(int orderId);
        Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber);
        Task<List<Invoice>> GetUserInvoicesAsync(int userId, int page, int pageSize);
        Task<int> GetUserInvoicesCountAsync(int userId);
        Task<List<Invoice>> GetOverdueInvoicesAsync();
        Task<string> GenerateInvoiceNumberAsync();
    }
}
