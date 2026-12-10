using Chess.ChessPieces;
using Chess.EventArguments;
using Chess.Exeptions;
using System.Collections.Generic;
using System;

namespace Chess.General
{
    /// <summary>
    /// Игровое поле
    /// </summary>
    public class Field
    {
        private FieldSquare[,] field = new FieldSquare[8, 8];
        private List<ChessPiece> allPieces = new List<ChessPiece>();
        public IReadOnlyList<ChessPiece> AllPieces { get => allPieces; }
        public event EventHandler PieceReplaced;
        public event EventHandler PieceEaten;
        public Field()
        {
            InitField();
        }

        public FieldSquare[,] GetField()
        {
            FieldSquare[,] tmp = new FieldSquare[8, 8];
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    tmp[i, j] = field[i, j];
                }
            }
            return tmp;
        }
        /// <summary>
        /// Взять фигуру с поля по заданным координатам, при этом удаляя ее с поля
        /// </summary>
        /// <param name="_i"></param>
        /// <param name="_j"></param>
        /// <returns>Взятая с поля фигура</returns>
        /// <exception cref="ThereIsNoPieceException"></exception>
        public ChessPiece TakePiece(int _i, int _j)
        {
            FieldSquare tmpSquare = field[_i, _j];
            if (tmpSquare.IsEmpty()) throw new ThereIsNoPieceException();
            return tmpSquare.TakePiece();
        }
        /// <summary>
        /// Поставить фигуру на поле по заданным координатам
        /// </summary>
        /// <param name="_i"></param>
        /// <param name="_j"></param>
        /// <param name="p">Фигура для установки на поле</param>
        public void PlacePiece(int _i, int _j, ChessPiece p)
        {
            var Square = field[_i, _j];
            
            if (!Square.IsEmpty() && Square.storagedPiece.myTeam.id != p.myTeam.id)
            {
                PieceEaten?.Invoke(this, new EatenArgs(p, Square.storagedPiece));

                allPieces.Remove(Square.storagedPiece);
                Square.storagedPiece.Dispose();
                PieceReplaced -= Square.storagedPiece.CheckMyPath;
            }


            Square.PlacePiece(p);
            p.ChangeCurrentSquare(Square);

            p.CheckMyPath(this, EventArgs.Empty);

            PieceReplaced?.Invoke(this, EventArgs.Empty);
        }
        /// <summary>
        /// Атакуется ли переданная клетка поля переданной командой
        /// </summary>
        /// <param name="fs">Клетка для проверки</param>
        /// <param name="byTeam">Атакующая команда</param>
        /// <returns>Атакует ли переданная команда переданную клетку поля</returns>
        public bool IsSquareAttackedByEnemyOf(FieldSquare fs, Team myTeam)
        {
            foreach (var piece in allPieces)
            {
                if (piece.myTeam.id == myTeam.id) continue;
                if (piece.AttacksSquare(fs, this)) return true;
            }
            return false;
        }

        /// <summary>
        /// Находится ли король переданнйо команды под шахом
        /// </summary>
        /// <param name="team">Команда короля</param>
        /// <returns>Является ли король под шахом</returns>
        public bool IsKingInCheck(Team team)
        {
            var king = FindKing(team);
            if (king == null) return false;
            return IsSquareAttackedByEnemyOf(king.currentSquare, team);
        }

        /// <summary>
        /// Найти короля переданной команды на поле
        /// </summary>
        /// <param name="team">Команда для поиска короля</param>
        /// <returns></returns>
        public KingPiece FindKing(Team team)
        {
            foreach (var p in allPieces)
            {
                if (p is KingPiece king && king.myTeam.id == team.id)
                    return king;
            }
            return null;
        }
        /// <summary>
        /// Симулировать ход, не вызывая события, чтобы проверить легальность хода
        /// </summary>
        /// <typeparam name="T">Тип параметра</typeparam>
        /// <param name="piece">Фигура, ход которой симулируется</param>
        /// <param name="to">Куда симулируется ход</param>
        /// <param name="action">Действие</param>
        /// <returns>Результат хода</returns>
        public T WithSimulatedMove<T>(ChessPiece piece, FieldSquare to, Func<T> action)
        {
            FieldSquare from = piece.currentSquare;
            bool pieceWasOnBoard = from.storagedPiece == piece;   //фигура реально на доске?
            ChessPiece captured = to.storagedPiece;

            if (pieceWasOnBoard) from.TakePiece();
            to.TakePiece();
            to.PlacePiece(piece);
            piece.ChangeCurrentSquare(to);

            if (captured != null) allPieces.Remove(captured);

            try
            {
                return action();
            }
            finally
            {
                to.TakePiece();
                if (pieceWasOnBoard) from.PlacePiece(piece);
                piece.ChangeCurrentSquare(from);

                if (captured != null)
                {
                    to.PlacePiece(captured);
                    allPieces.Add(captured);
                }
            }
        }

        /// <summary>
        /// Отобразить игровое поле, с цветыми выделениями фигур и клеток поля
        /// </summary>
        /// <param name="p">Фигура "в руке" - поле selectedPiece из класса Game</param>
        /// <param name="curTurn">Команда, которая ходяит прямо сейчас</param>
        //public void Show(ChessPiece p, Team curTurn)
        //{
        //    Write("  ");
        //    for(int j = 0; j < field.GetLength(1); j++) Write($"{j + 1} ");
        //    Write($"\t Ход команды: "); Paint($"{curTurn.id} ", curTurn.teamColor, false); WriteLine($"| Счет: {curTurn.score} | Фигур осталось: {curTurn.piecesCount}");

        //    if (p == null)
        //    {
        //        for (int i = 0; i < field.GetLength(0); i++)
        //        {
        //            Write($"{i + 1} ");
        //            for (int j = 0; j < field.GetLength(1); j++)
        //            {
        //                if (!field[i, j].IsEmpty())
        //                {
        //                    Paint($"{field[i, j].storagedPiece?.mySymbol} ", field[i, j].storagedPiece.myTeam.teamColor, false);
        //                }
        //                else
        //                {
        //                    Write($"{GeneralProjectSettings.emptySquareFiller} ");
        //                }
        //            }
        //            WriteLine();
        //        }
        //    }
        //    else
        //    {
                
        //        for (int i = 0; i < field.GetLength(0); i++)
        //        {
        //            Write($"{i + 1} ");
        //            for (int j = 0; j < field.GetLength(1); j++)
        //            {
        //                if (p.IsSquareInMyPath(field[i, j]))
        //                {
        //                    ConsoleColor clr = ConsoleColor.Magenta;

        //                    if (field[i, j].IsEmpty()) clr = GeneralProjectSettings.availableSquaresColor;
        //                    else clr = ConsoleColor.Red;

        //                    var tmp = field[i, j].storagedPiece == null ? GeneralProjectSettings.emptySquareFiller : field[i, j].storagedPiece?.mySymbol;
        //                    Paint($"{tmp } ", clr, false);
        //                }
        //                else
        //                {
        //                    if (!field[i, j].IsEmpty())
        //                    {
        //                        Paint($"{field[i, j].storagedPiece?.mySymbol} ", field[i, j].storagedPiece.myTeam.teamColor, false);
        //                    }
        //                    else
        //                    {
        //                        Write($"{GeneralProjectSettings.emptySquareFiller} ");
        //                    }
        //                }
        //            }
        //            WriteLine();
        //        }
        //    }
            
        //}

        /// <summary>
        /// Получить клетку поля
        /// </summary>
        /// <param name="i"></param>
        /// <param name="j"></param>
        /// <returns></returns>
        public FieldSquare GetSquare(int i, int j)
        {
            return field[i, j];
        }
        /// <summary>
        /// Добавить фигуру в игру. Используется, чтобы при инициализации поля первый раз добавлять фигуру на поле
        /// </summary>
        /// <param name="p">Добавляемая фигура</param>
        public void AddPieceInGame(ChessPiece p)
        {
            allPieces.Add(p);

            PlacePiece(p.currentSquare.i, p.currentSquare.j, p);
            PieceReplaced += p.CheckMyPath;

            PieceReplaced?.Invoke(this, EventArgs.Empty);
        }
        /// <summary>
        /// Получить длинну игрового поля
        /// </summary>
        /// <returns></returns>
        public int GetLengthOfField()
        {
            return field.GetLength(0);
        }
        //=====================
        /// <summary>
        /// Инициализация поля
        /// </summary>
        private void InitField()
        {
            for (int i = 0; i < field.GetLength(0); i++)
            {
                for (int j = 0; j < field.GetLength(1); j++)
                {
                    field[i, j] = new FieldSquare(i, j);
                }
            }
        }
    }
}
