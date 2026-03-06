using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Cart
{
    public class AddCartItemDto
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
    }
}
