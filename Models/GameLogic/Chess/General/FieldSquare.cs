using Chess.ChessPieces;
using System;

namespace Chess.General
{
    /// <summary>
    /// Клетка игрового поля
    /// </summary>
    public class FieldSquare
    {
        public ChessPiece storagedPiece { get; private set; } = null;

        public int i { get; private set; }
        public int j { get; private set; }

        public FieldSquare(int _x, int _y)
        {
            i = _x;
            j = _y;
        }

        /// <summary>
        /// Есть ли в конкретной клетке фигура
        /// </summary>
        /// <returns>Есть ли фигура</returns>
        public bool IsEmpty()
        {
            return storagedPiece == null;
        }

        /// <summary>
        /// Взять фигуру с клетки
        /// </summary>
        /// <returns>Фигура в клетке</returns>
        public ChessPiece TakePiece()
        {
            var tmp = storagedPiece;
            storagedPiece = null;

            return tmp;
        }

        /// <summary>
        /// Поставить фигуру, при этом удалив ее из конкретной клетки
        /// </summary>
        /// <param name="p"></param>
        /// <exception cref="ArgumentException">Выбрасывется если фигура была null</exception>
        public void PlacePiece(ChessPiece p)
        {
            if (p == null) throw new ArgumentException("Фигура оказалась null");

            storagedPiece = p;
        }
    }
}
