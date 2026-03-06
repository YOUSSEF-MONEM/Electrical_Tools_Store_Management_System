using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.Repositories
{
    public class InvoiceRepository : BaseRepository<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(ElectricalToolsStoreDbContext dbContext) : base(dbContext) { }

        public async Task<Invoice?> GetByOrderIdAsync(int orderId)
            => await _dbContext.Invoices
                .Include(i => i.Order)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.OrderId == orderId);

        public async Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber)
            => await _dbContext.Invoices
                .Include(i => i.Order)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);

        public async Task<List<Invoice>> GetUserInvoicesAsync(int userId, int page, int pageSize)
            => await _dbContext.Invoices
                .Where(i => i.UserId == userId)
                .Include(i => i.Order)
                .OrderByDescending(i => i.IssuedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public async Task<int> GetUserInvoicesCountAsync(int userId)
            => await _dbContext.Invoices.CountAsync(i => i.UserId == userId);

        public async Task<List<Invoice>> GetOverdueInvoicesAsync()
            => await _dbContext.Invoices
                .Where(i => !i.IsPaid && i.DueDate < DateTime.UtcNow)
                .Include(i => i.User)
                .Include(i => i.Order)
                .OrderBy(i => i.DueDate)
                .ToListAsync();

        public async Task<string> GenerateInvoiceNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var last = await _dbContext.Invoices
                .Where(i => i.InvoiceNumber.StartsWith($"INV-{year}-"))
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync();

            int next = 1;
            if (last is not null)
            {
                var parts = last.InvoiceNumber.Split('-');
                next = int.Parse(parts[^1]) + 1;
            }

            return $"INV-{year}-{next:D6}"; // INV-2024-000001
        }
    }
}