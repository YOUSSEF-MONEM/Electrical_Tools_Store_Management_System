using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        // ✅ overload 1 — رسالة حرة
        // throw new NotFoundException("المنتج غير موجود");
        public NotFoundException(string message)
            : base(message) { }

        // ✅ overload 2 — اسم الـ Entity + الـ Id تلقائياً
        // throw new NotFoundException(nameof(Product), id);
        public NotFoundException(string entityName, object id)
            : base($"{entityName} بالمعرف '{id}' غير موجود") { }
    }
}
