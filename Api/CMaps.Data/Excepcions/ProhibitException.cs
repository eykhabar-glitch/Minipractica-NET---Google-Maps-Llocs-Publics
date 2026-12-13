using System;
using System.Collections.Generic;
using System.Text;

namespace CMaps.Data.Excepcions
{
    public class ProhibitException : CMapsException
    {
        public ProhibitException(string message) : base(message)
        {
        }
    }
}
