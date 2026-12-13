using System;
using System.Collections.Generic;
using System.Text;

namespace CMaps.Data.Excepcions
{
    public class NoIdentificatException : CMapsException
    {
        public NoIdentificatException(string message) : base(message)
        {
        }
    }
}
