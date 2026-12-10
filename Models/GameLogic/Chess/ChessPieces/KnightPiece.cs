using Chess.General;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessPieces
{
    internal class KnightPiece : ChessPiece
    {
        public KnightPiece(Team team, FieldSquare fs)
        {
            myTeam = team;
            currentSquare = fs;

            mySymbol = '♘';

            InitPiece();
        }

        public override bool AttacksSquare(FieldSquare fs, Field field)
        {
            int di = Math.Abs(fs.i - currentSquare.i);
            int dj = Math.Abs(fs.j - currentSquare.j);
            return (di == 1 && dj == 2) || (di == 2 && dj == 1);
        }

        public override void CheckMyPath(object sender, EventArgs a)
        {
            int[] iShift = { 2, 2, -2, -2, 1, -1, 1, -1 };
            int[] jShift = { 1, -1, 1, -1, 2, 2, -2, -2 };

            whereIcanGo.Clear();
            if (!(sender is Field)) throw new ArgumentException("Событие было вызвано не игровым полем");
            if (sender == null) throw new ArgumentException("Отправитель оказался null");

            var field = sender as Field;

            for (int i = 0; i < iShift.Length; i++)
            {
                try
                {
                    var square = field.GetSquare(currentSquare.i + iShift[i], currentSquare.j + jShift[i]);

                    if (!square.IsEmpty() && square.storagedPiece.myTeam.id == myTeam.id)
                    {
                        continue;
                    }

                    whereIcanGo.Add(square);
                }
                catch (IndexOutOfRangeException)
                {
                    //в цикле идет проверка доступных клеток, если проверка вышла за пределы игровой доски, происходит ошибка,
                    //но ее достаточно просто поймать - действий не требуется
                }
                
            }

        }
    }
}
