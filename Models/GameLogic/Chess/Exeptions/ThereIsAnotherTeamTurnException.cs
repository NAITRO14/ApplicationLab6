using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.Exeptions
{
    internal class ThereIsAnotherTeamTurnException : Exception
    {
        public ThereIsAnotherTeamTurnException() { }
        public ThereIsAnotherTeamTurnException(string message) : base(message) { }
        public ThereIsAnotherTeamTurnException(string message, Exception InnerException) : base(message, InnerException) { }

    }
}
