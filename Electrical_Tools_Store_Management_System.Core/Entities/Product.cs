using ElectricalToolsStore.Core.Enums;
using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;

namespace ElectricalToolsStore.Core.Entities
{
    public class Product : IEntity
    {
        // ══════════════════════════════════════════════════
        //                    Properties
        // ══════════════════════════════════════════════════

        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;//
        public string Description { get; private set; } = string.Empty;//

        // الأسعار
        public decimal Price { get; private set; }//



        // المخزون
        public int StockQuantity { get; private set; }//
        public int LowStockThreshold { get; private set; } = 10;

        // التعريف
        public string? Barcode { get; private set; }//
       // public string SKU { get; private set; } //رمز التخزين التعريفي

        // التواريخ
        public DateTime CreatedAt { get; private set; }//
        public DateTime? UpdatedAt { get; private set; }

        // الخصم
        public decimal DiscountPercentage { get; private set; }//

        // الوحدة
        public UnitOfMeasurement UnitOfMeasurement { get; private set; }//

        // الوسائط
        public string? ProductVideoURL { get; private set; }

        // الحالة
        public bool IsActive { get; private set; } = true;
        public bool IsFeatured { get; private set; } = false;

        // Foreign Keys
        public int CategoryId { get; private set; }//
        public int BrandId { get; private set; }//

        // Relationships
        public Category? Category { get; private set; }
        public Brand? Brand { get; private set; }

        // ✅ FIX: مكنش ينفع يتعدل من بره الـ entity
        private readonly List<ProductImage> _productImages = new();
        public IReadOnlyCollection<ProductImage> ProductImages => _productImages.AsReadOnly();
        private readonly List<OrderItem> _orderItems = new();
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();



        // ══════════════════════════════════════════════════
        //               Domain Events
        // ══════════════════════════════════════════════════

        // ✅ NEW: عشان نبعت events للـ handlers من غير ما نكسر الـ encapsulation
        //private readonly List<IDomainEvent> _domainEvents = new();
        //public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        //public void ClearDomainEvents() => _domainEvents.Clear();

        //private void AddDomainEvent(IDomainEvent domainEvent) =>
        //    _domainEvents.Add(domainEvent);

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════

        private Product() { }

        public static Product Create(
            string name,
            string description,
            decimal Price,
            int stockQuantity,
            UnitOfMeasurement unitOfMeasurement,
            int categoryId,
            int brandId,
            string? barcode = null,
            decimal discountPercentage = 0)
        {
            var product = new Product();

            product.SetName(name);
            product.SetDescription(description);
            product.SetPrice(Price);
            product.SetStockQuantity(stockQuantity);
            product.SetUnit(unitOfMeasurement);
            product.SetCategoryId(categoryId);
            product.SetBrandId(brandId);
            product.SetBarcode(barcode);
            product.SetDiscountPercentage(discountPercentage);

            product.CreatedAt = DateTime.UtcNow;

            // ✅ NEW: بنبعت event إن منتج اتنشأ
           // product.AddDomainEvent(new ProductCreatedEvent(product.Id, product.Name));

            return product;
        }

        // ══════════════════════════════════════════════════
        //               Computed Properties
        // ══════════════════════════════════════════════════

        public decimal FinalPrice =>
            Price * (1 - DiscountPercentage / 100);



        public bool IsInStock => StockQuantity > 0;
        public bool IsLowStock => StockQuantity <= LowStockThreshold  && StockQuantity > 0;

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════

        public void Update(
            string name,
            string description,
            decimal Price,
            UnitOfMeasurement unit,
            int categoryId,
            int brandId,
            decimal discountPercentage)
        {
            SetName(name);
            SetDescription(description);
            SetPrice(Price);
            SetUnit(unit);
            SetCategoryId(categoryId);
            SetBrandId(brandId);
            SetDiscountPercentage(discountPercentage);

            MarkAsUpdated();
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("الكمية يجب أن تكون أكبر من صفر");

            StockQuantity += quantity;
            MarkAsUpdated();
        }

        public void DeductStock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("الكمية يجب أن تكون أكبر من صفر");

            if (quantity > StockQuantity)
                throw new DomainException("الكمية المطلوبة أكبر من الكمية المتاحة");

            StockQuantity -= quantity;
            MarkAsUpdated();

            // ✅ NEW: بنبعت event لو المخزون وصل للـ threshold عشان نبعت notification
            //if (IsLowStock)
                //AddDomainEvent(new ProductLowStockEvent(Id, Name, StockQuantity));
        }

        public void SetFeatured(bool featured)
        {
            IsFeatured = featured;
            MarkAsUpdated();
        }

        public void Activate()
        {
            if (IsActive) return; // ✅ FIX: متعملش update لو مفيش تغيير
            IsActive = true;
            MarkAsUpdated();
        }

        public void Deactivate()
        {
            if (!IsActive) return; // ✅ FIX: متعملش update لو مفيش تغيير
            IsActive = false;
            MarkAsUpdated();

            // ✅ NEW: بنبعت event إن المنتج اتعطل
           // AddDomainEvent(new ProductDeactivatedEvent(Id, Name));
        }

        public void SetLowStockThreshold(int threshold)
        {
            if (threshold < 0)
                throw new DomainException("حد التنبيه لا يمكن أن يكون سالباً");

            LowStockThreshold = threshold;
            MarkAsUpdated();
        }

        // ✅ FIX: null أو empty = remove، مش throw
        public void SetProductVideoURL(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                ProductVideoURL = null;
                MarkAsUpdated();
                return;
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                throw new DomainException("رابط الفيديو غير صالح");

            ProductVideoURL = url.Trim();
            MarkAsUpdated();
        }

        // ✅ FIX: بقت تستدعي SetProductVideoURL عشان منكررش الـ logic
        public void RemoveProductVideoURL() => SetProductVideoURL(null);

        public void UpdateBarcode(string? barcode)
        {
            SetBarcode(barcode);
            MarkAsUpdated();
        }

        //public decimal GetPriceForUser(bool isWholesale, int quantity)
        //{
        //    if (isWholesale && quantity >= MinWholesaleQty)
        //        return FinalWholesalePrice;

        //    return FinalRetailPrice;
        //}

        // ✅ NEW: إضافة صورة من خلال الـ entity مش من بره
        //public void AddImage(ProductImage image)
        //{
        //    ArgumentNullException.ThrowIfNull(image);
        //    _productImages.Add(image);
        //    MarkAsUpdated();
        //}

        //public void RemoveImage(int imageId)
        //{
        //    var image = _productImages.FirstOrDefault(i => i.Id == imageId);

        //    if (image is null)
        //        throw new DomainException("الصورة غير موجودة");

        //    _productImages.Remove(image);
        //    MarkAsUpdated();
        //}

        // في Product.cs
        public void AddImage(ProductImage image)
        {
            // لو مفيش صور — الأولى Main تلقائياً
            if (!ProductImages.Any())
                image.SetAsMain();
            if(ProductImages.Count >= 6)
                throw new DomainException("لا يمكن إضافة أكثر من 6 صور للمنتج");
            _productImages.Add(image);
        }

        public void RemoveImage(ProductImage image)
        {
            _productImages.Remove(image);
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        // ✅ FIX: الـ setters دلوقتي private عشان محدش يستدعيها من بره
        // الـ Update والـ Create بس اللي يستخدموهم
        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("اسم المنتج مطلوب");
            if (name.Length > 200)
                throw new DomainException("اسم المنتج لا يتجاوز 200 حرف");
            Name = name.Trim();
        }

        private void SetDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException("وصف المنتج مطلوب");
            if (description.Length > 2000)
                throw new DomainException("وصف المنتج لا يتجاوز 2000 حرف");
            Description = description.Trim();
        }

        private void SetPrice(decimal retailPrice)
        {
            if (retailPrice <= 0)
                throw new DomainException("سعر التجزئة يجب أن يكون أكبر من صفر");

            Price = retailPrice;

        }



        private void SetUnit(UnitOfMeasurement unit)
        {
            if (!Enum.IsDefined(typeof(UnitOfMeasurement), unit))
                throw new DomainException("وحدة القياس غير صالحة");
            UnitOfMeasurement = unit;
        }

        private void SetCategoryId(int categoryId)
        {
            if (categoryId <= 0)
                throw new DomainException("يجب تحديد تصنيف صالح للمنتج");
            CategoryId = categoryId;
        }

        private void SetBrandId(int brandId)
        {
            if (brandId <= 0)
                throw new DomainException("يجب تحديد علامة تجارية صالحة للمنتج");
            BrandId = brandId;
        }

        private void SetDiscountPercentage(decimal discountPercentage)
        {
            if (discountPercentage < 0 || discountPercentage > 100)
                throw new DomainException("نسبة الخصم يجب أن تكون بين 0 و 100");
            DiscountPercentage = discountPercentage;
        }

        private void SetStockQuantity(int stockQuantity)
        {
            if (stockQuantity < 0)
                throw new DomainException("الكمية في المخزن لا يمكن أن تكون سالبة");
            StockQuantity = stockQuantity;
        }

        private void SetBarcode(string? barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                Barcode = null;
                return;
            }
            if (barcode.Length > 50)
                throw new DomainException("الباركود لا يمكن أن يتجاوز 50 حرفاً");
            Barcode = barcode.Trim();
        }

        // ✅ NEW: helper عشان منكررش السطر ده في كل مكان
        private void MarkAsUpdated() => UpdatedAt = DateTime.UtcNow;
    }
}