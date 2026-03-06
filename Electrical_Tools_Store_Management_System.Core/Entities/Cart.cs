using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;

namespace ElectricalToolsStore.Core.Entities
{
    public class Cart : IEntity
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // ✅ FIX: محمية من التعديل من بره — زي ما عملنا في Product و User
        private readonly List<CartItem> _items = new();
        public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

        // ══ Computed ══════════════════════════════════════
        public decimal TotalPrice => _items.Sum(i => i.SubTotal);
        public int TotalItems => _items.Count;

        // ══ EF Core Only ══════════════════════════════════
        private Cart() { }

        // ══ Factory Method ════════════════════════════════
        // ✅ FIX: اسم الـ Method بقى Create مش CreATE
        public static Cart Create(int userId)
        {
            var cart = new Cart();
            cart.SetUserId(userId);
            cart.CreatedAt = DateTime.UtcNow;
            return cart;
        }

        // ══ Methods ═══════════════════════════════════════

        public void AddItem(int productId, decimal quantity, decimal unitPrice)
        {
            // لو المنتج موجود في الكارت — نزود الكمية بس
            var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem is not null)
            {
                existingItem.IncreaseQuantity(quantity);
            }
            else
            {
                // ✅ مش بنمرر CartId هنا لأن EF بيربطه تلقائياً
                var item = CartItem.Create(productId, quantity, unitPrice);
                _items.Add(item);
            }

            MarkAsUpdated();
        }

        public void RemoveItem(int productId)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId)
                ?? throw new DomainException("المنتج غير موجود في الكارت");

            _items.Remove(item);
            MarkAsUpdated();
        }

        public void UpdateItemQuantity(int productId, decimal newQuantity)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId)
                ?? throw new DomainException("المنتج غير موجود في الكارت");

            item.SetQuantity(newQuantity);
            MarkAsUpdated();
        }

        public void Clear()
        {
            _items.Clear();
            MarkAsUpdated();
        }

        // ══ Private Setters ═══════════════════════════════
        private void SetUserId(int userId)
        {
            if (userId <= 0)
                throw new DomainException("معرف المستخدم يجب أن يكون أكبر من صفر");
            UserId = userId;
        }

        private void MarkAsUpdated() => UpdatedAt = DateTime.UtcNow;
    }
}