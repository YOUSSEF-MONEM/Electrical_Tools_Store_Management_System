using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;

namespace ElectricalToolsStore.Core.Entities
{
    public class CartItem : IEntity
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int CartId { get; private set; }
        public DateTime AddedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // Relationships
        public Cart Cart { get; private set; } = null!;
        public Product Product { get; private set; } = null!;

        // ══ Computed ══════════════════════════════════════
        // ✅ NEW: السعر الإجمالي للعنصر
        public decimal SubTotal => Quantity * UnitPrice;

        // ══ EF Core Only ══════════════════════════════════
        private CartItem() { }

        // ══ Factory Method ════════════════════════════════
        // ✅ FIX: مش محتاج CartId هنا — EF بيربطه تلقائياً عبر Cart.AddItem
        public static CartItem Create(int productId, decimal quantity, decimal unitPrice)
        {
            var item = new CartItem();
            item.SetProductId(productId);
            item.SetQuantity(quantity);
            item.SetUnitPrice(unitPrice);
            item.AddedAt = DateTime.UtcNow;
            return item;
        }

        // ══ Methods ═══════════════════════════════════════

        // ✅ public عشان Cart.UpdateItemQuantity تكالها
        public void SetQuantity(decimal quantity)
        {
            if (quantity <= 0)
                throw new DomainException("الكمية يجب أن تكون أكبر من صفر");
            Quantity = quantity;             // ✅ FIX: كانت ناسية السطر ده!
            UpdatedAt = DateTime.UtcNow;
        }

        public void IncreaseQuantity(decimal amount)
        {
            if (amount <= 0)
                throw new DomainException("الكمية المضافة يجب أن تكون أكبر من صفر");
            Quantity += amount;
            UpdatedAt = DateTime.UtcNow;
        }

        // ✅ NEW: لو السعر اتغير في المنتج نقدر نحدثه في الكارت
        public void UpdateUnitPrice(decimal newPrice)
        {
            SetUnitPrice(newPrice);
            UpdatedAt = DateTime.UtcNow;
        }

        // ══ Private Setters ═══════════════════════════════
        private void SetUnitPrice(decimal unitPrice)
        {
            if (unitPrice <= 0)
                throw new DomainException("سعر الوحدة يجب أن يكون أكبر من صفر");
            UnitPrice = unitPrice;           // ✅ FIX: كانت ناسية السطر ده!
        }

        private void SetProductId(int productId)
        {
            if (productId <= 0)
                throw new DomainException("معرف المنتج يجب أن يكون أكبر من صفر");
            ProductId = productId;           // ✅ FIX: كانت ناسية السطر ده!
        }
    }
}