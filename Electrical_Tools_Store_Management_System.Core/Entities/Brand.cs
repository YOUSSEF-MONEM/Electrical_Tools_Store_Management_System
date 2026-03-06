using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;

namespace ElectricalToolsStore.Core.Entities
{
    public class Brand : IEntity
    {
        // ══════════════════════════════════════════════════
        //                    Properties
        // ══════════════════════════════════════════════════
        public int Id { get; private set; }
        public string BrandName { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // ✅ FIX: IReadOnlyCollection بدل List
        private readonly List<Product> _products = new();
        public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════
        private Brand() { }

        // ✅ FIX: بقت static
        public static Brand Create(string brandName, string? description = null)
        {
            var brand = new Brand();
            brand.SetBrandName(brandName);
            brand.SetDescription(description);
            brand.CreatedAt = DateTime.UtcNow; // ✅ FIX: UtcNow بدل Now
            return brand;
        }

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════
        public void Update(string brandName, string? description = null)
        {
            SetBrandName(brandName);
            SetDescription(description);
            UpdatedAt = DateTime.UtcNow;
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════
        private void SetBrandName(string brandName)
        {
            if (string.IsNullOrWhiteSpace(brandName))
                throw new DomainException("اسم العلامة التجارية مطلوب");
            if (brandName.Length > 100)
                throw new DomainException("اسم العلامة التجارية لا يتجاوز 100 حرف");
            BrandName = brandName.Trim();
        }

        private void SetDescription(string? description)
        {
            if (description is not null && description.Length > 500)
                throw new DomainException("وصف العلامة التجارية لا يتجاوز 500 حرف");
            Description = description?.Trim();
        }
    }
}