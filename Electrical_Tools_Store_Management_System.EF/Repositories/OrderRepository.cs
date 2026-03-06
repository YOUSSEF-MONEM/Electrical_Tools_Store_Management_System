using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Enums;
using ElectricalToolsStore.Core.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.Repositories
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(ElectricalToolsStoreDbContext dbContext) : base(dbContext) { }

        public async Task<Order?> GetOrderWithDetailsAsync(int orderId)
            => await _dbContext.Orders
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                //.Include(o => o.Coupon)
                .FirstOrDefaultAsync(o => o.Id == orderId);

        public async Task<Order?> GetByOrderNumberAsync(string orderNumber)
            => await _dbContext.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

        public async Task<List<Order>> GetUserOrdersAsync(int userId, int page, int pageSize)
            => await _dbContext.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public async Task<int> GetUserOrdersCountAsync(int userId)
            => await _dbContext.Orders.CountAsync(o => o.UserId == userId);

        public async Task<List<Order>> GetAllOrdersAsync(int page, int pageSize, OrderStatus? status = null)
        {
            var query = _dbContext.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(o => o.Status == status.Value);

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetAllOrdersCountAsync(OrderStatus? status = null)
        {
            var query = _dbContext.Orders.AsQueryable();
            if (status.HasValue)
                query = query.Where(o => o.Status == status.Value);
            return await query.CountAsync();
        }

        public async Task<string> GenerateOrderNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var last = await _dbContext.Orders
                .Where(o => o.OrderNumber.StartsWith($"ORD-{year}-"))
                .OrderByDescending(o => o.Id)
                .FirstOrDefaultAsync();

            int next = 1;
            if (last is not null)
            {
                var parts = last.OrderNumber.Split('-');
                next = int.Parse(parts[^1]) + 1;
            }

            return $"ORD-{year}-{next:D6}";  // ORD-2024-000001
        }




    }
}
