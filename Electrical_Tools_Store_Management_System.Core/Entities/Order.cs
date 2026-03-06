using ElectricalToolsStore.Core.Enums;
using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Entities
{
    public class Order : IEntity
    {
        public int Id { get; private set; }
        public string OrderNumber { get; private set; } = string.Empty;
        public int UserId { get; private set; }
        public OrderType OrderType { get; private set; }
        public OrderStatus Status { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public PaymentStatus PaymentStatus { get; private set; }

        public decimal SubTotal { get; private set; }
        public decimal ShippingCost { get; private set; }
        public decimal DiscountAmount { get; private set; }
        public decimal TotalAmount { get; private set; }

        // Shipping Snapshot
        public string ShippingRecipientName { get; private set; } = string.Empty;
        public string ShippingPhone { get; private set; } = string.Empty;
        public string ShippingGovernorate { get; private set; } = string.Empty;
        public string ShippingCity { get; private set; } = string.Empty;
        public string ShippingStreet { get; private set; } = string.Empty;
        public string? ShippingDetails { get; private set; }

        public int? CouponId { get; private set; }
        public string? CouponCode { get; private set; }
        public string? Notes { get; private set; }
        public string? AdminNotes { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? ConfirmedAt { get; private set; }
        public DateTime? ShippedAt { get; private set; }
        public DateTime? DeliveredAt { get; private set; }
        public DateTime? CancelledAt { get; private set; }

        // ✅ FIX: محمية من التعديل من بره
        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        // Relationships
        public User User { get; private set; } = null!;
        public Invoice? Invoice { get; private set; }
       // public Coupon? Coupon { get; private set; }

        // ══ EF Core Only ══
        private Order() { }

        // ══ Factory Method ════════════════════════════════
        public static Order Create(
            int userId,
            OrderType orderType,
            PaymentMethod paymentMethod,
            string shippingRecipientName,
            string shippingPhone,
            string shippingGovernorate,
            string shippingCity,
            string shippingStreet,
            string? shippingDetails = null,
            string? notes = null)
        {
            if (userId <= 0)
                throw new DomainException("معرف المستخدم غير صحيح");
            if (string.IsNullOrWhiteSpace(shippingRecipientName))
                throw new DomainException("اسم المستلم مطلوب");
            if (string.IsNullOrWhiteSpace(shippingPhone))
                throw new DomainException("رقم هاتف الشحن مطلوب");
            if (string.IsNullOrWhiteSpace(shippingGovernorate))
                throw new DomainException("المحافظة مطلوبة");
            if (string.IsNullOrWhiteSpace(shippingCity))
                throw new DomainException("المدينة مطلوبة");
            if (string.IsNullOrWhiteSpace(shippingStreet))
                throw new DomainException("الشارع مطلوب");

            return new Order
            {
                UserId = userId,
                OrderType = orderType,
                PaymentMethod = paymentMethod,
                Status = OrderStatus.Pending,
                PaymentStatus = PaymentStatus.Pending,
                ShippingRecipientName = shippingRecipientName.Trim(),
                ShippingPhone = shippingPhone.Trim(),
                ShippingGovernorate = shippingGovernorate.Trim(),
                ShippingCity = shippingCity.Trim(),
                ShippingStreet = shippingStreet.Trim(),
                ShippingDetails = shippingDetails?.Trim(),
                Notes = notes?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
        }

        // ══ Methods ═══════════════════════════════════════

        public void SetOrderNumber(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                throw new DomainException("رقم الطلب مطلوب");
            OrderNumber = orderNumber;
        }

        public void AddItem(OrderItem item)
        {
            ArgumentNullException.ThrowIfNull(item);
            _items.Add(item);
            RecalculateTotals();
        }

        public void SetShippingCost(decimal cost)
        {
            if (cost < 0)
                throw new DomainException("تكلفة الشحن لا يمكن أن تكون سالبة");
            ShippingCost = cost;
            RecalculateTotals();
        }

        public void ApplyCoupon(int couponId, string couponCode, decimal discountAmount)
        {
            if (discountAmount < 0)
                throw new DomainException("قيمة الخصم لا يمكن أن تكون سالبة");
            CouponId = couponId;
            CouponCode = couponCode;
            DiscountAmount = discountAmount;
            RecalculateTotals();
        }

        // ── Status Transitions ────────────────────────────
        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException("لا يمكن تأكيد طلب ليس في حالة انتظار");
            Status = OrderStatus.Confirmed;
            ConfirmedAt = DateTime.UtcNow;
        }

        public void StartProcessing()
        {
            if (Status != OrderStatus.Confirmed)
                throw new DomainException("الطلب يجب أن يكون مؤكداً أولاً");
            Status = OrderStatus.Processing;
        }

        public void Ship()
        {
            if (Status != OrderStatus.Processing)
                throw new DomainException("الطلب يجب أن يكون في مرحلة التجهيز");
            Status = OrderStatus.Shipped;
            ShippedAt = DateTime.UtcNow;
        }

        public void Deliver()
        {
            if (Status != OrderStatus.Shipped)
                throw new DomainException("الطلب يجب أن يكون في مرحلة الشحن");
            Status = OrderStatus.Delivered;
            DeliveredAt = DateTime.UtcNow;
            if (PaymentMethod == PaymentMethod.Cash)
                PaymentStatus = PaymentStatus.Paid;
        }

        public void Cancel(string reason)
        {
            if (Status is OrderStatus.Delivered or OrderStatus.Shipped)
                throw new DomainException("لا يمكن إلغاء طلب تم شحنه أو تسليمه");
            if (string.IsNullOrWhiteSpace(reason))
                throw new DomainException("سبب الإلغاء مطلوب");
            Status = OrderStatus.Cancelled;
            CancelledAt = DateTime.UtcNow;
            AdminNotes = reason;
        }

        public void MarkAsPaid() => PaymentStatus = PaymentStatus.Paid;
        public void AddAdminNote(string note) => AdminNotes = note;

        // ── Private ───────────────────────────────────────
        private void RecalculateTotals()
        {
            SubTotal = _items.Sum(i => i.SubTotal);
            TotalAmount = SubTotal + ShippingCost - DiscountAmount;
            if (TotalAmount < 0) TotalAmount = 0;
        }
    }
}
