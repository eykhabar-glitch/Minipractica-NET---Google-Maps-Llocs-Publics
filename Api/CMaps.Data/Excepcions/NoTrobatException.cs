using System;
using System.Collections.Generic;
using System.Text;

namespace CMaps.Data.Excepcions
{
    public class NoTrobatException : CMapsException
    {
        public NoTrobatException(string message) : base(message)
        {
        }
    }
}
