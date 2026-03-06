using ElectricalToolsStore.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Product
{
    public class GetProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        // الأسعار
        public decimal Price { get; set; }
        public decimal FinalPrice { get; set; }


        // المخزون
        public int StockQuantity { get; set; }

        // الوحدة
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        // التصنيف والماركة
        public int CategoryId { get; set; }
        public int BrandId { get; set; }

        // اختيارية
        public string? Barcode { get; set; }
        public string? SKU { get; set; }
        public decimal DiscountPercentage { get; set; } = 0;


        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsInStock { get; set; }
        public bool IsLowStock { get; set; }





    }
}
