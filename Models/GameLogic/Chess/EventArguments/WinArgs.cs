using Chess.ChessPieces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.EventArguments
{
    internal class WinArgs : EventArgs
    {
        public ChessPiece piece { get; private set; }
        public WinArgs(ChessPiece p)
        {
            piece = p;
        }
    }
}
