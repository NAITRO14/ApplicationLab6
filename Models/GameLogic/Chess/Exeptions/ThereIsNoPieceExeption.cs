using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.Exeptions
{
    internal class ThereIsNoPieceException : Exception
    {
        public ThereIsNoPieceException() { }
        public ThereIsNoPieceException(string message) : base(message) { }
        public ThereIsNoPieceException(string message, Exception InnerException) : base(message, InnerException) { }
    }
}
