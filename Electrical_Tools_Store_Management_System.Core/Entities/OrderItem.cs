using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Entities
{
    public class OrderItem : IEntity
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public int ProductId { get; private set; }
        public string ProductName { get; private set; } = string.Empty;
        public string? ProductBarcode { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal DiscountPercentage { get; private set; }

        public decimal SubTotal =>
            Quantity * UnitPrice * (1 - DiscountPercentage / 100);

        public Order Order { get; private set; } = null!;
        public Product Product { get; private set; } = null!;

        // ══ EF Core Only ══
        private OrderItem() { }

        // ══ Factory Method ════════════════════════════════
        public static OrderItem Create(
            int productId,
            string productName,
            int quantity,
            decimal unitPrice,
            decimal discountPercentage = 0,
            string? productBarcode = null)
        {
            if (productId <= 0)
                throw new DomainException("معرف المنتج غير صحيح");
            if (string.IsNullOrWhiteSpace(productName))
                throw new DomainException("اسم المنتج مطلوب");
            if (quantity <= 0)
                throw new DomainException("الكمية يجب أن تكون أكبر من صفر");
            if (unitPrice <= 0)
                throw new DomainException("السعر يجب أن يكون أكبر من صفر");
            if (discountPercentage < 0 || discountPercentage > 100)
                throw new DomainException("نسبة الخصم يجب أن تكون بين 0 و 100");

            return new OrderItem
            {
                ProductId = productId,
                ProductName = productName.Trim(),   // ✅ Snapshot
                ProductBarcode = productBarcode?.Trim(),
                Quantity = quantity,
                UnitPrice = unitPrice,            // ✅ Snapshot
                DiscountPercentage = discountPercentage
            };
        }
    }
}
