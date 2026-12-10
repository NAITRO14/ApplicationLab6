using Chess.ChessPieces;
using Chess.EventArguments;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Chess.General
{
    /// <summary>
    /// Команда
    /// </summary>
    public class Team
    {
        public Color teamColor { get; private set; }
        public int id { get; private set; }
        public int score { get; private set; }
        public int piecesCount { get; private set; } = 0;
        public event EventHandler iWon;
        public Team(int _id, Color clr)
        {
            id = _id;
            teamColor = clr;
            score = 0;
        }

        /// <summary>
        /// Добавить счет команде
        /// </summary>
        public void IncreaseScore()
        {
            score += 1;
        }
        /// <summary>
        /// Увеличить счетчик фигур в команде
        /// </summary>
        public void AddPiece()
        {
            piecesCount += 1;
        }
        /// <summary>
        /// Уменьшить счетчик фигур в команде
        /// </summary>
        public void RemovePiece()
        {
            piecesCount -= 1;
        }
        /// <summary>
        /// Вызвать событие iWon
        /// </summary>
        /// <param name="p">Фигура, обеспечившая победу</param>
        public void IWon(ChessPiece p)
        {
            iWon?.Invoke(this, new WinArgs(p));
        }
    }
}
