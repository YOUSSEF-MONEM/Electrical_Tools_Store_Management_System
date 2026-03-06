using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Invoice
{
    public class CreateInvoiceDto
    {
        public int OrderId { get; set; }
        public decimal TaxPercentage { get; set; } = 14; // 14% افتراضي
        public decimal DiscountAmount { get; set; } = 0;
        public int DueDays { get; set; } = 30; // استحقاق بعد 30 يوم
        public string? Notes { get; set; }
    }
}
