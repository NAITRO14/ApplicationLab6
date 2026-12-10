using Chess.General;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessPieces
{
    internal class RookPiece : ChessPiece
    {
        public RookPiece(Team team, FieldSquare fs)
        {
            myTeam = team;
            currentSquare = fs;
            mySymbol = '♖';
            InitPiece();
        }

        public override bool AttacksSquare(FieldSquare fs, Field field)
        {
            return CheckMyPathFunctions.AttacksStraight(this, fs, field);
        }
        public override void CheckMyPath(object sender, EventArgs a)
        {
            whereIcanGo.Clear();
            whereIcanGo.AddRange(CheckMyPathFunctions.Linear(this, GetField(sender)));
        }
    }
}
