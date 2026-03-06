using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Application.DTOs.Order;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Enums;
using ElectricalToolsStore.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;

        public OrderService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // ── PlaceOrder ────────────────────────────────────
        public async Task<OrderDto> PlaceOrderAsync(int userId, CreateOrderDto dto)
        {
            // 1. جيب الكارت
            var cart = await _uow.Carts.GetCartWithItemsAsync(userId);
            if (cart is null || !cart.Items.Any())
                throw new DomainException("الكارت فارغة");

            // 2. Parse PaymentMethod
            if (!Enum.TryParse<PaymentMethod>(dto.PaymentMethod, out var paymentMethod))
                throw new DomainException("طريقة الدفع غير صحيحة");

            // 3. إنشاء الـ Order
            var order = Order.Create(
                userId: userId,
                orderType: OrderType.Retail,
                paymentMethod: paymentMethod,
                shippingRecipientName: dto.RecipientName,
                shippingPhone: dto.Phone,
                shippingGovernorate: dto.Governorate,
                shippingCity: dto.City,
                shippingStreet: dto.Street,
                shippingDetails: dto.ShippingDetails,
                notes: dto.Notes
            );

            // 4. توليد Order Number
            var orderNumber = await _uow.Orders.GenerateOrderNumberAsync();
            order.SetOrderNumber(orderNumber);

            // 5. تحويل CartItems لـ OrderItems + خصم المخزون
            foreach (var cartItem in cart.Items)
            {
                var product = await _uow.Products.GetByIdAsync(cartItem.ProductId)
                    ?? throw new NotFoundException("Product", cartItem.ProductId);

                if (!product.IsActive)
                    throw new DomainException($"المنتج '{product.Name}' غير متاح حالياً");

                // خصم المخزون — بيعمل Validation جوه الـ Entity
                product.DeductStock((int)cartItem.Quantity);

                var orderItem = OrderItem.Create(
                    productId: product.Id,
                    productName: product.Name,       // ✅ Snapshot
                    quantity: (int)cartItem.Quantity,
                    unitPrice: cartItem.UnitPrice, // ✅ Snapshot بسعر وقت الإضافة للكارت
                    discountPercentage: product.DiscountPercentage,
                    productBarcode: product.Barcode
                );

                order.AddItem(orderItem);
            }

            // 6. كوبون
            //if (!string.IsNullOrWhiteSpace(dto.CouponCode))
            //{
            //    var coupon = await _uow.Coupons.GetByCodeAsync(dto.CouponCode)
            //        ?? throw new DomainException("كود الخصم غير صحيح");

            //    if (!coupon.IsValid(order.SubTotal))
            //        throw new DomainException("كود الخصم غير صالح أو منتهي");

            //    var discount = coupon.CalculateDiscount(order.SubTotal);
            //    order.ApplyCoupon(coupon.Id, coupon.Code, discount);
            //    coupon.IncrementUsage();
            //}

            // 7. تكلفة الشحن
            order.SetShippingCost(CalculateShippingCost(dto.Governorate));

            // 8. حفظ + إفراغ الكارت
            await _uow.Orders.AddAsync(order);
            cart.Clear();
            await _uow.SaveChangesAsync();

            return MapToDto(order);
        }

        // ── GetMyOrders ───────────────────────────────────
        public async Task<PaginatedOrdersDto> GetMyOrdersAsync(int userId, int page, int pageSize)
        {
            var orders = await _uow.Orders.GetUserOrdersAsync(userId, page, pageSize);
            var count = await _uow.Orders.GetUserOrdersCountAsync(userId);

            return new PaginatedOrdersDto
            {
                Orders = orders.Select(MapToDto).ToList(),
                TotalCount = count,
                Page = page,
                PageSize = pageSize
            };
        }

        // ── GetMyOrderById ────────────────────────────────
        public async Task<OrderDto> GetMyOrderByIdAsync(int userId, int orderId)
        {
            var order = await _uow.Orders.GetOrderWithDetailsAsync(orderId)
                ?? throw new NotFoundException("Order", orderId);

            // ✅ User مش يقدر يشوف أوردر حد تاني
            if (order.UserId != userId)
                throw new UnauthorizedException();

            return MapToDto(order);
        }

        // ── CancelMyOrder ─────────────────────────────────
        public async Task CancelMyOrderAsync(int userId, int orderId, CancelOrderDto dto)
        {
            var order = await _uow.Orders.GetOrderWithDetailsAsync(orderId)
                ?? throw new NotFoundException("Order", orderId);

            if (order.UserId != userId)
                throw new UnauthorizedException();

            order.Cancel(dto.Reason);

            // إرجاع المخزون
            foreach (var item in order.Items)
            {
                var product = await _uow.Products.GetByIdAsync(item.ProductId);
                product?.AddStock(item.Quantity);
            }

            await _uow.SaveChangesAsync();
        }

        // ── Admin Methods ─────────────────────────────────
        public async Task<PaginatedOrdersDto> GetAllOrdersAsync(int page, int pageSize, string? status)
        {
            OrderStatus? orderStatus = null;
            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<OrderStatus>(status, out var parsed))
                orderStatus = parsed;

            var orders = await _uow.Orders.GetAllOrdersAsync(page, pageSize, orderStatus);
            var count = await _uow.Orders.GetAllOrdersCountAsync(orderStatus);

            return new PaginatedOrdersDto
            {
                Orders = orders.Select(MapToDto).ToList(),
                TotalCount = count,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<OrderDto> GetOrderByIdAsync(int orderId)
        {
            var order = await _uow.Orders.GetOrderWithDetailsAsync(orderId)
                ?? throw new NotFoundException("Order", orderId);
            return MapToDto(order);
        }

        public async Task ConfirmOrderAsync(int orderId)
        {
            var order = await GetOrderOrThrowAsync(orderId);
            order.Confirm();
            await _uow.SaveChangesAsync();
        }

        public async Task StartProcessingAsync(int orderId)
        {
            var order = await GetOrderOrThrowAsync(orderId);
            order.StartProcessing();
            await _uow.SaveChangesAsync();
        }

        public async Task ShipOrderAsync(int orderId)
        {
            var order = await GetOrderOrThrowAsync(orderId);
            order.Ship();
            await _uow.SaveChangesAsync();
        }

        public async Task DeliverOrderAsync(int orderId)
        {
            var order = await GetOrderOrThrowAsync(orderId);
            order.Deliver();
            await _uow.SaveChangesAsync();
        }

        public async Task CancelOrderAsync(int orderId, CancelOrderDto dto)
        {
            var order = await GetOrderOrThrowAsync(orderId);
            order.Cancel(dto.Reason);

            foreach (var item in order.Items)
            {
                var product = await _uow.Products.GetByIdAsync(item.ProductId);
                product?.AddStock(item.Quantity);
            }

            await _uow.SaveChangesAsync();
        }

        // ══ Private Helpers ═══════════════════════════════
        private async Task<Order> GetOrderOrThrowAsync(int orderId)
            => await _uow.Orders.GetOrderWithDetailsAsync(orderId)
               ?? throw new NotFoundException("Order", orderId);

        private static decimal CalculateShippingCost(string governorate)
        {
            // ✅ منطق بسيط — تقدر تعقده بعدين
            return governorate.Trim().ToLower() == "القاهرة" ? 30 : 50;
        }

        private static OrderDto MapToDto(Order o) => new()
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            Status = o.Status.ToString(),
            PaymentMethod = o.PaymentMethod.ToString(),
            PaymentStatus = o.PaymentStatus.ToString(),
            SubTotal = o.SubTotal,
            ShippingCost = o.ShippingCost,
            Discount = o.DiscountAmount,
            TotalAmount = o.TotalAmount,
            CouponCode = o.CouponCode,
            CreatedAt = o.CreatedAt,
            RecipientName = o.ShippingRecipientName,
            Phone = o.ShippingPhone,
            Governorate = o.ShippingGovernorate,
            City = o.ShippingCity,
            Street = o.ShippingStreet,
            ShippingDetails = o.ShippingDetails,
            Items = o.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                SubTotal = i.SubTotal
            }).ToList()
        };
    }
}
