using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Exceptions
{
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message = "غير مصرح لك بهذه العملية")
            : base(message) { }
    }
}
