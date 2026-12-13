using System;
using System.Collections.Generic;
using System.Text;

namespace CMaps.Data.Excepcions
{
    public class ConflicteException : CMapsException
    {
        public ConflicteException(string message) : base(message)
        {
        }
    }
}
