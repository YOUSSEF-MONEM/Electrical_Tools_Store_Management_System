using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Brand
{
    public class CreateBrandDto
    {
        public string BrandName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
