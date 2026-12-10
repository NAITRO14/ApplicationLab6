using Chess.ChessPieces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.EventArguments
{
    internal class EatenArgs : EventArgs
    {
        public ChessPiece HasEaten { get; private set; }
        public ChessPiece IsEaten { get; private set; }
        public EatenArgs(ChessPiece hasEaten, ChessPiece isEaten)
        {
            HasEaten = hasEaten;
            IsEaten = isEaten;
        }
    }
}
