using Chess.General;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessPieces
{
    public class KingPiece : ChessPiece
    {
        public KingPiece(Team team, FieldSquare fs)
        {
            myTeam = team;
            currentSquare = fs;
            mySymbol = '♚';

            InitPiece();
        }
        public override void CheckMyPath(object sender, EventArgs a)
        {
            whereIcanGo.Clear();

            Field field = GetField(sender);

            int[] iShift = new int[] { 1, 1, 1, 0, 0, -1, -1, -1 };
            int[] jShift = new int[] { 1, 0, -1, 1, -1, 1, 0, -1 };

            if (!(field is Field)) throw new ArgumentException("Событие было вызвано не игровым полем");
            if (field == null) throw new ArgumentException("Отправитель оказался null");

            for (int i = 0; i < iShift.Length; i++)
            {
                try
                {
                    var tmpSquare = field.GetSquare(currentSquare.i + iShift[i], currentSquare.j + jShift[i]);

                    if ((!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam == myTeam) || IsThisSquareIsInMyKillersPath(tmpSquare, field))
                    {
                        continue;
                    }

                    whereIcanGo.Add(tmpSquare);

                }
                catch (IndexOutOfRangeException)
                {
                    //в цикле идет проверка доступных клеток, если проверка вышла за пределы игровой доски, происходит ошибка,
                    //но ее достаточно просто поймать - действий не требуется
                }
            }

        }

        public override bool AttacksSquare(FieldSquare fs, Field field)
        {
            int di = Math.Abs(fs.i - currentSquare.i);
            int dj = Math.Abs(fs.j - currentSquare.j);

            if (di == 0 && dj == 0) return false;   // своя клетка — не атака
            return di <= 1 && dj <= 1;
        }

        /// <summary>
        /// Проверить, может ли на переданную клетку сходить враг
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public bool IsThisSquareIsInMyKillersPath(FieldSquare fs, Field field)
        {
            return field.IsSquareAttackedByEnemyOf(fs, myTeam);
        }
    }
}
