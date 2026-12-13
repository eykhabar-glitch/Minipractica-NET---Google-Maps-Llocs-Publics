using System;
using System.Collections.Generic;
using System.Text;

namespace CMaps.Data.Excepcions
{
    public class CMapsException : Exception
    {
        public CMapsException(string message) : base(message)
        {
        }
    }
}
