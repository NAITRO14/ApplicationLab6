using Chess.General;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessPieces
{
    internal class PawnPiece : ChessPiece
    {
        public PawnPiece(Team team, FieldSquare cS)
        {
            myTeam = team;
            currentSquare = cS;

            mySymbol = '♙';

            InitPiece();
        }

        public override bool AttacksSquare(FieldSquare fs, Field field)
        {
            int teamMult = myTeam.id == 1 ? 1 : -1;
            int di = fs.i - currentSquare.i;
            int dj = Math.Abs(fs.j - currentSquare.j);

            return di == teamMult && dj == 1;
        }

        public override void CheckMyPath(object sender, EventArgs a)
        {
            Field f = GetField(sender);
            int teamMult = myTeam.id == 1 ? 1 : -1;

            try
            {
                whereIcanGo.Clear();
                if (!IsItMyFirstGo)
                {
                    var s = f.GetSquare(currentSquare.i + teamMult, currentSquare.j);
                    if (s.IsEmpty())
                    {
                        whereIcanGo.Add(s);
                    }
                }
                else
                {
                    for (int i = 1; i <= 2; i++)
                    {
                        var s = f.GetSquare(currentSquare.i + i * teamMult, currentSquare.j);
                        if (s.IsEmpty())
                        {
                            whereIcanGo.Add(s);
                        }
                        else
                        {
                            break;
                        }
                    }
                }


                for(int i = -1; i <= 1; i += 2)
                {
                    try
                    {
                        var square = f.GetSquare(currentSquare.i + teamMult, currentSquare.j + i);
                        if (!square.IsEmpty() && (square.storagedPiece.myTeam != myTeam))
                        {
                            whereIcanGo.Add(square);
                        }
                    }
                    catch(IndexOutOfRangeException) { }
                }
                
                //whereIcanGo.Add(f.GetSquare(currentSquare.i + teamMult, currentSquare.j - 1));
            }
            catch (IndexOutOfRangeException)
            {

            }

            

            //whereIcanGo = CheckMyPathFunctions.AroundMe(this, GetField(sender));
        }

    }
}
