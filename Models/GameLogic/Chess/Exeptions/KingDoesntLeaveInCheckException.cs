using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.Exeptions
{
    internal class KingDoesntLeaveInCheckException : Exception
    {
        public KingDoesntLeaveInCheckException() { }
    }
}
