using System;
using System.Collections.Generic;
using System.Text;

namespace CMaps.Data.Excepcions
{
    public class DadesInvalidesException : CMapsException
    {
        public DadesInvalidesException(string message) : base(message)
        {
        }
    }
}
