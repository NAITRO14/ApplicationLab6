using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.Exeptions
{
    internal class GameOverException : Exception
    {
        public GameOverException() { }
        public GameOverException(string message) : base(message) { }
        public GameOverException(string message, Exception InnerException) : base(message, InnerException) { }
        
    }
}
