using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.Exeptions
{
    internal class PieceCantGoThereException : Exception
    {
        public PieceCantGoThereException() { }
        public PieceCantGoThereException(string message) : base(message) { }
        public PieceCantGoThereException(string message, Exception InnerException) : base(message, InnerException) { } 
    }
}
