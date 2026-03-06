using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Enums
{
    public enum OrderStatus
    {
        Pending=1,
        Confirmed,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }
}
