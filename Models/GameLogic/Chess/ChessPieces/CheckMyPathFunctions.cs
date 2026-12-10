using Chess.General;
using System;
using System.Collections.Generic;

namespace Chess.ChessPieces
{
    /// <summary>
    /// функции для добавления в конкретную фигуру клеток пути по определенному правилу
    /// </summary>
    internal class CheckMyPathFunctions
    {
        /// <summary>
        /// Добавить в путь клетки по строкам и столбцам
        /// </summary>
        /// <param name="p">Фигура, куда добавить</param>
        /// <param name="field"></param>
        /// <returns></returns>
        public static List<FieldSquare> Linear(ChessPiece p, Field field)
        {
            List<FieldSquare> tmp = new List<FieldSquare>();

            for (int i = p.currentSquare.i - 1; i >= 0; i--)
            {
                var square = field.GetSquare(i, p.currentSquare.j);

                if(!square.IsEmpty())
                {
                    if (square.storagedPiece?.myTeam.id == p.myTeam.id)
                    {
                        break;
                    }
                    else if (square.storagedPiece?.myTeam.id != p.myTeam.id)
                    {
                        tmp.Add(square);
                        break;
                    }
                }
                else tmp.Add(square);

            }

            for (int i = p.currentSquare.i + 1; i < field.GetLengthOfField(); i++)
            {
                var square = field.GetSquare(i, p.currentSquare.j);
                if (!square.IsEmpty())
                {
                    if (square.storagedPiece?.myTeam.id == p.myTeam.id)
                    {
                        break;
                    }
                    else if (square.storagedPiece?.myTeam.id != p.myTeam.id)
                    {
                        tmp.Add(square);
                        break;
                    }
                }
                else tmp.Add(square);
            }

            //=====

            for (int j = p.currentSquare.j - 1; j >= 0; j--)
            {
                var square = field.GetSquare(p.currentSquare.i, j);
                if (!square.IsEmpty())
                {
                    if (square.storagedPiece?.myTeam.id == p.myTeam.id)
                    {
                        break;
                    }
                    else if (square.storagedPiece?.myTeam.id != p.myTeam.id)
                    {
                        tmp.Add(square);
                        break;
                    }
                }
                else tmp.Add(square);
            }

            for (int j = p.currentSquare.j + 1; j < field.GetLengthOfField(); j++)
            {
                var square = field.GetSquare(p.currentSquare.i, j);
                if (!square.IsEmpty())
                {
                    if (square.storagedPiece?.myTeam.id == p.myTeam.id)
                    {
                        break;
                    }
                    else if (square.storagedPiece?.myTeam.id != p.myTeam.id)
                    {
                        tmp.Add(square);
                        break;
                    }
                }
                else tmp.Add(square);
            }

            return tmp;
        }
        /// <summary>
        /// Добавить в путь клетки по диагоналям
        /// </summary>
        /// <param name="p">Фигура, куда добавить</param>
        /// <param name="field"></param>
        /// <returns></returns>
        public static List<FieldSquare> Diagonal(ChessPiece p, Field field)
        {
            List<FieldSquare> tmpRes = new List<FieldSquare>();

            int i = p.currentSquare.i + 1; // вниз
            int j = p.currentSquare.j + 1;

            while (i < field.GetLengthOfField() && j < field.GetLengthOfField())
            {
                var tmpSquare = field.GetSquare(i, j);

                if (!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam == p.myTeam)
                {
                    break;
                }
                else if (!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam != p.myTeam)
                {
                    tmpRes.Add(tmpSquare);
                    break;
                }

                tmpRes.Add(tmpSquare);
                
                i++;
                j++;
            }

            i = p.currentSquare.i - 1;
            j = p.currentSquare.j - 1;
            while (i >= 0 && j >= 0)
            {
                var tmpSquare = field.GetSquare(i, j);

                if (!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam == p.myTeam)
                {
                    break;
                }
                else if (!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam != p.myTeam)
                {
                    tmpRes.Add(tmpSquare);
                    break;
                }

                tmpRes.Add(tmpSquare);

                i--;
                j--;
            }

            i = p.currentSquare.i - 1;
            j = p.currentSquare.j + 1;
            while (i >= 0 && j < field.GetLengthOfField())
            {
                var tmpSquare = field.GetSquare(i, j);

                if (!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam == p.myTeam)
                {
                    break;
                }
                else if(!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam != p.myTeam)
                {
                    tmpRes.Add(tmpSquare);
                    break;
                }

                tmpRes.Add(tmpSquare);

                i--;
                j++;
            }

            i = p.currentSquare.i + 1;
            j = p.currentSquare.j - 1;
            while (i < field.GetLengthOfField() && j >= 0)
            {
                var tmpSquare = field.GetSquare(i, j);

                if (!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam == p.myTeam)
                {
                    break;
                }
                else if (!tmpSquare.IsEmpty() && tmpSquare.storagedPiece.myTeam != p.myTeam)
                {
                    tmpRes.Add(tmpSquare);
                    break;
                }

                tmpRes.Add(tmpSquare);

                i++;
                j--;
            }

            return tmpRes;
        }

        //==================

        // 
        /// <summary>
        /// Бьёт ли фигура p клетку fs по прямой (ладья)
        /// </summary>
        /// <param name="p">Фигура, от каторой клетки проверить</param>
        /// <param name="fs">До какой клетки проверить</param>
        /// <param name="field"></param>
        /// <returns></returns>
        public static bool AttacksStraight(ChessPiece p, FieldSquare fs, Field field)
        {
            if (fs.i != p.currentSquare.i && fs.j != p.currentSquare.j) return false;
            if (fs == p.currentSquare) return false;
            return IsPathClear(p, fs, field);
        }

        /// <summary>
        /// Бьёт ли по диагонали (слон)
        /// </summary>
        /// <param name="p">Фигура, от каторой клетки проверить</param>
        /// <param name="fs">До какой клетки проверить</param>
        /// <param name="field"></param>
        /// <returns></returns>
        public static bool AttacksDiagonal(ChessPiece p, FieldSquare fs, Field field)
        {
            int di = fs.i - p.currentSquare.i;
            int dj = fs.j - p.currentSquare.j;

            if (Math.Abs(di) != Math.Abs(dj)) return false;
            if (di == 0) return false;   // та же клетка
            return IsPathClear(p, fs, field);
        }

        /// <summary>
        /// Путь свободен между currentSquare и fs (не включая конечную клетку)
        /// </summary>
        /// <param name="p">Фигура, от каторой клетки проверить</param>
        /// <param name="fs">До какой клетки проверить</param>
        /// <param name="field"></param>
        /// <returns></returns>
        private static bool IsPathClear(ChessPiece p, FieldSquare fs, Field field)
        {
            int di = Math.Sign(fs.i - p.currentSquare.i);
            int dj = Math.Sign(fs.j - p.currentSquare.j);

            int i = p.currentSquare.i + di;
            int j = p.currentSquare.j + dj;

            while (i != fs.i || j != fs.j)
            {
                if (!field.GetSquare(i, j).IsEmpty()) return false;
                i += di;
                j += dj;
            }
            return true;
        }
    }
}
