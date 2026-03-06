using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;

namespace ElectricalToolsStore.Core.Entities
{
    public class ProductImage : IEntity
    {
        // ══════════════════════════════════════════════════
        //                    Properties
        // ══════════════════════════════════════════════════
        public int Id { get; private set; }
        public string ImageURL { get; private set; } = string.Empty;
        public bool IsMain { get; private set; } = false; // ✅ NEW: الصورة الرئيسية للمنتج
        public int DisplayOrder { get; private set; } = 0; // ✅ NEW: ترتيب الصور
        public DateTime CreatedAt { get; private set; }

        // Foreign Key
        public int ProductId { get; private set; }

        // Navigation
        public Product Product { get; private set; } = null!;

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════
        private ProductImage() { }

        // ✅ FIX: بقت static + مش محتاج productId في الـ Create
        // لأن الـ ProductId بيتحدد من خلال Product.AddImage() مش من هنا
        public static ProductImage Create(string imageURL, bool isMain = false, int displayOrder = 0)
        {
            var productImage = new ProductImage();
            productImage.SetImageURL(imageURL);
            productImage.IsMain = isMain;
            productImage.DisplayOrder = displayOrder;
            productImage.CreatedAt = DateTime.UtcNow;
            return productImage;
        }

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════

        // ✅ FIX: الـ Update بقت بتحدث الـ URL بس
        // ProductId مش المفروض يتغير بعد الإنشاء
        public void UpdateURL(string imageURL)
        {
            SetImageURL(imageURL);
        }

        public void SetAsMain()
        {
            IsMain = true;
        }

        public void UnsetAsMain()
        {
            IsMain = false;
        }

        public void SetDisplayOrder(int order)
        {
            if (order < 0)
                throw new DomainException("ترتيب الصورة لا يمكن أن يكون سالباً");
            DisplayOrder = order;
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════
        private void SetImageURL(string imageURL)
        {
            if (string.IsNullOrWhiteSpace(imageURL))
                throw new DomainException("رابط الصورة مطلوب");
            if (imageURL.Length > 500)
                throw new DomainException("رابط الصورة لا يتجاوز 500 حرف");
            if (string.IsNullOrWhiteSpace(imageURL))
            {
                ImageURL = null;
                return;
            }

            ImageURL = imageURL.Trim();
        }
    }
}