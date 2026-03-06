using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Order
{
    public class CreateOrderDto
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public string RecipientName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Governorate { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string? ShippingDetails { get; set; }
        public string? Notes { get; set; }
       // public string? CouponCode { get; set; }
    }
}
