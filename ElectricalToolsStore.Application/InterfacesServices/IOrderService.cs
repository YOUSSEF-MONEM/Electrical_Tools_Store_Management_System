using ElectricalToolsStore.Application.DTOs.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface IOrderService
    {
        // Customer
        Task<OrderDto> PlaceOrderAsync(int userId, CreateOrderDto dto);
        Task<PaginatedOrdersDto> GetMyOrdersAsync(int userId, int page, int pageSize);
        Task<OrderDto> GetMyOrderByIdAsync(int userId, int orderId);
        Task CancelMyOrderAsync(int userId, int orderId, CancelOrderDto dto);

        // Admin
        Task<PaginatedOrdersDto> GetAllOrdersAsync(int page, int pageSize, string? status);
        Task<OrderDto> GetOrderByIdAsync(int orderId);
        Task ConfirmOrderAsync(int orderId);
        Task StartProcessingAsync(int orderId);
        Task ShipOrderAsync(int orderId);
        Task DeliverOrderAsync(int orderId);
        Task CancelOrderAsync(int orderId, CancelOrderDto dto);
    }
}
