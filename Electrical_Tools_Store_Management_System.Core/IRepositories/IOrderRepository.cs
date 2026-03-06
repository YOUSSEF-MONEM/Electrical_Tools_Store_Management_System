using Electrical_Tools_Store_Management_System.Core.IRepository;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.IRepositories
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<Order?> GetOrderWithDetailsAsync(int orderId);
        Task<Order?> GetByOrderNumberAsync(string orderNumber);
        Task<List<Order>> GetUserOrdersAsync(int userId, int page, int pageSize);
        Task<int> GetUserOrdersCountAsync(int userId);
        Task<List<Order>> GetAllOrdersAsync(int page, int pageSize, OrderStatus? status = null);
        Task<int> GetAllOrdersCountAsync(OrderStatus? status = null);
        Task<string> GenerateOrderNumberAsync();
    }
}
