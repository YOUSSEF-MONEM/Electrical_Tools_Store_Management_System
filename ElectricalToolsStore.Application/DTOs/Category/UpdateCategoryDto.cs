using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Category
{
    public class UpdateCategoryDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryDescription { get; set; }
        public int? ParentCategoryId { get; set; }
    }
}
