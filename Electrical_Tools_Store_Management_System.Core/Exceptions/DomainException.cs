using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Exceptions
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
    }
}
