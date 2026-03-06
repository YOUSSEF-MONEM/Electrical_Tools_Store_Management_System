using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Exceptions
{
    // ✅ ترث من DomainException — بتتمسك معاها في نفس الـ catch
    public class InsufficientStockException : DomainException
    {
        public InsufficientStockException(string productName, int available, int requested)
            : base($"الكمية المطلوبة ({requested}) من '{productName}' غير متوفرة. المتاح: {available}") { }
    }
}
