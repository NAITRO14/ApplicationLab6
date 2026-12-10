using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.Exeptions
{
    internal class AnotherPieceIsAlredyInHandException : Exception
    {
        public AnotherPieceIsAlredyInHandException() { }
        public AnotherPieceIsAlredyInHandException(string message) : base(message) { }

    }
}
