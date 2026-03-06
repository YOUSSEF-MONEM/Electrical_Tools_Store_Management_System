using ElectricalToolsStore.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Product
{
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public UnitOfMeasurement Unit { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public decimal DiscountPercentage { get; set; }

    }
}
