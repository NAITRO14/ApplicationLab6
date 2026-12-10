using Chess.General;
using System;

namespace Chess.ChessPieces
{
    internal class Bishop : ChessPiece
    {
        public Bishop(Team team, FieldSquare fs)
        {
            myTeam = team;
            currentSquare = fs;
            mySymbol = '♗';

            InitPiece();
        }

        public override bool AttacksSquare(FieldSquare fs, Field field)
        {
            return CheckMyPathFunctions.AttacksDiagonal(this, fs, field);
        }
        public override void CheckMyPath(object sender, EventArgs a)
        {
            whereIcanGo.Clear();
            whereIcanGo.AddRange(CheckMyPathFunctions.Diagonal(this, GetField(sender)));
        }
    }
}
