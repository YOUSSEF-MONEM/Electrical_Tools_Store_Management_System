using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;

namespace ElectricalToolsStore.Core.Entities
{
    public class Category : IEntity
    {
        // ══════════════════════════════════════════════════
        //                    Properties
        // ══════════════════════════════════════════════════
        public int Id { get; private set; }
        public string CategoryName { get; private set; } = string.Empty;
        public string? CategoryDescription { get; private set; } // ✅ FIX: optional مش مطلوب
        public int? ParentCategoryId { get; private set; }
        public DateTime CreatedAt { get; private set; }  // ✅ FIX: CreatedAt بدل CreateAt
        public DateTime? UpdatedAt { get; private set; } // ✅ FIX: UpdatedAt بدل UpdateAt

        // Relationships
        public Category? ParentCategory { get; private set; }

        // ✅ FIX: IReadOnlyCollection بدل List
        private readonly List<Product> _products = new();
        public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

        private readonly List<Category> _subCategories = new();
        public IReadOnlyCollection<Category> SubCategories => _subCategories.AsReadOnly();

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════
        private Category() { }

        // ✅ FIX: بقت static
        public static Category Create(
            string categoryName,
            string? categoryDescription = null,
            int? parentCategoryId = null)
        {
            var category = new Category();
            category.SetCategoryName(categoryName);
            category.SetCategoryDescription(categoryDescription);
            category.SetParentCategoryId(parentCategoryId);
            category.CreatedAt = DateTime.UtcNow;
            return category;
        }

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════
        public void Update(
            string categoryName,
            string? categoryDescription = null,
            int? parentCategoryId = null)
        {
            SetCategoryName(categoryName);
            SetCategoryDescription(categoryDescription);
            SetParentCategoryId(parentCategoryId);
            UpdatedAt = DateTime.UtcNow;
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════
        private void SetCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                throw new DomainException("اسم التصنيف مطلوب");
            if (categoryName.Length < 3)
                throw new DomainException("اسم التصنيف لا يقل عن 3 أحرف");
            if (categoryName.Length > 50)
                throw new DomainException("اسم التصنيف لا يتجاوز 50 حرف");
            CategoryName = categoryName.Trim();
        }

        private void SetCategoryDescription(string? categoryDescription)
        {
            if (categoryDescription is null)
            {
                CategoryDescription = null;
                return;
            }
            if (categoryDescription.Length > 500)
                throw new DomainException("وصف التصنيف لا يتجاوز 500 حرف");
            CategoryDescription = categoryDescription.Trim();
        }

        private void SetParentCategoryId(int? parentCategoryId)
        {
            if (parentCategoryId is null)
            {
                ParentCategoryId = null;
                return;
            }
            if (parentCategoryId <= 0)
                throw new DomainException("معرف التصنيف الأب غير صالح");
            if (Id != 0 && parentCategoryId == Id)
                throw new DomainException("التصنيف لا يمكن أن يكون أباً لنفسه");
            ParentCategoryId = parentCategoryId;
        }
    }
}