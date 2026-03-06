using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Exceptions
{
    // ✅ ترث من DomainException — بتتمسك في نفس الـ catch block
    public class BadRequestException : DomainException
    {
        public BadRequestException(string message) : base(message) { }
    }
}
