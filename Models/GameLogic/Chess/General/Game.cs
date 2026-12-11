using Chess.ChessPieces;
using Chess.EventArguments;
using Chess.Exeptions;
using static System.Console;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using ApplicationLab6.Models.GameLogic.Chess.EventArguments;

namespace Chess.General
{
    /// <summary>
    /// Игра
    /// </summary>
    public class Game
    {
        public event EventHandler<GameOverArgs> GameOver;

        public Field field;
        public ChessPiece selectedPiece { get; private set; } = null;
        public Team team1 { get; private set; }
        public Team team2 { get; private set; }
        public Team currentTurn { get; private set; }

        //====================================
        public Game(Field f)
        {
            field = f;

            team1 = new Team(1, GeneralProjectSettings.team1Color);
            team2 = new Team(2, GeneralProjectSettings.team2Color);

            currentTurn = team1;

            field.PieceEaten += AddScoreToTeam;

            team1.iWon += (sender, e) => GameOver?.Invoke(this, new GameOverArgs(GetEnemyTeam(currentTurn).id, GetEnemyTeam(currentTurn).teamColor));
            team2.iWon += (sender, e) => GameOver?.Invoke(this, new GameOverArgs(GetEnemyTeam(currentTurn).id, GetEnemyTeam(currentTurn).teamColor));
        }

        public void CancelMove()
        {
            field.PlacePiece(selectedPiece.currentSquare.i, selectedPiece.currentSquare.j, selectedPiece);
            selectedPiece = null;
        }
        
        public Color[,] GetColouredBoard()
        {
            var f = field.GetField();

            Color[,] res = new Color[8, 8];

            for (int i = 0; i < f.GetLength(0); i++)
            {
                for (int j = 0; j < f.GetLength(1); j++)
                {
                    var storagedPiece = f[i, j].storagedPiece;

                    if (selectedPiece == null)
                    {
                        if (storagedPiece == null)
                            res[i, j] = Color.White;
                        else res[i, j] = storagedPiece.myTeam.teamColor;
                    }
                    else
                    {
                        if (storagedPiece == null)
                        {
                            if (!selectedPiece.IsSquareInMyPath(f[i, j]))
                            {
                                res[i, j] = Color.White;
                            }
                            else res[i, j] = GeneralProjectSettings.availableSquaresColor;
                        }
                        else
                        {
                            if (selectedPiece.IsSquareInMyPath(f[i, j]) && storagedPiece.myTeam != selectedPiece.myTeam)
                            {
                                res[i, j] = Color.Red;
                            }
                            else res[i, j] = storagedPiece.myTeam.teamColor;
                        }
                    }

                    //res[i, j] = storagedPiece.myTeam.teamColor;
                }
            }

            return res;
        }

        /// <summary>
        /// Выбравить фигуру из клетки поля по указанным координатам
        /// </summary>
        /// <param name="i"></param>
        /// <param name="j"></param>
        /// <exception cref="ThereIsNoPieceException"></exception>
        /// <exception cref="ThereIsAnotherTeamTurnException"></exception>
        /// <exception cref="ThereIsNoSquaresToGoException"></exception>
        /// 
        public void SelectPiece(int i, int j)
        {
            //if (i == field.GetLengthOfField() || j == field.GetLengthOfField())
            //{
            //    DeclareADraw();
            //    return;
            //}

            var square = field.GetSquare(i, j);
            if (square.IsEmpty()) throw new ThereIsNoPieceException();
            if (selectedPiece != null) throw new AnotherPieceIsAlredyInHandException();
            if (square.storagedPiece?.myTeam != currentTurn) throw new ThereIsAnotherTeamTurnException();
            if(!square.storagedPiece.IsThereAnySquaresIcanGo()) throw new ThereIsNoSquaresToGoException();

            selectedPiece = field.TakePiece(i, j);
        }
        /// <summary>
        /// Проверить, легальный ли ход
        /// </summary>
        /// <param name="piece">Фигура, которой производится ход</param>
        /// <param name="toI">Куда идти по строке</param>
        /// <param name="toJ">Куда идти по столбцу</param>
        /// <returns>Легален ли ход</returns>
        private bool IsLegalMove(ChessPiece piece, int toI, int toJ)
        {
            FieldSquare to = field.GetSquare(toI, toJ);
            if (!piece.IsSquareInMyPath(to)) return false;

            bool leavesKingInCheck = field.WithSimulatedMove(piece, to, () => field.IsKingInCheck(piece.myTeam));
            return !leavesKingInCheck;
        }
        /// <summary>
        /// Првоерить есть ли хотя бы один легальный ход у переданной команды
        /// </summary>
        /// <param name="team">Команда, у которой проверяется возможность хода</param>
        /// <returns></returns>
        private bool HasAnyLegalMove(Team team)
        {
            foreach (var piece in field.AllPieces.ToList())
            {
                if (piece.myTeam.id != team.id) continue;

                foreach (var square in piece.WhereICanGo)
                {
                    if (IsLegalMove(piece, square.i, square.j)) return true;
                }
            }
            return false;
        }
        /// <summary>
        /// Проверить состояние поле после хода, выявить победителя, если есть
        /// </summary>
        private void CheckGameStateAfterMove()
        {
            bool inCheck = field.IsKingInCheck(currentTurn);
            bool hasMove = HasAnyLegalMove(currentTurn);

            if (!hasMove)
            {
                if (inCheck)
                {
                    // мат: currentTurn проиграл, побеждает enemy
                    Team enemy = GetEnemyTeam(currentTurn);
                    enemy.IWon(FindPieceAttackingKing(currentTurn));
                }
                else
                {
                    // пат
                    DeclareStalemate();
                }
            }
        }
        /// <summary>
        /// Получить команду, которая сейчас НЕ ходит, то есть врага команды, которая сейчас ходит
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        private Team GetEnemyTeam(Team t) => t == team1 ? team2 : team1;

        /// <summary>
        /// Переставить фигуру, которая сейчас в "руке"
        /// </summary>
        /// <param name="i"></param>
        /// <param name="j"></param>
        /// <exception cref="PieceCantGoThereException"></exception>
        /// <exception cref="KingDoesntLeaveInCheckException"></exception>
        public void ReplacePiece(int i, int j)
        {
            if (selectedPiece == null) return;

            if (i < 0 || j < 0)
            {
                field.PlacePiece(selectedPiece.currentSquare.i, selectedPiece.currentSquare.j, selectedPiece);
                selectedPiece = null;
                return;
            }

            FieldSquare to = field.GetSquare(i, j);

            if (!selectedPiece.IsSquareInMyPath(to))
                throw new PieceCantGoThereException();

            bool leavesKingInCheck = field.WithSimulatedMove(selectedPiece, to, () => field.IsKingInCheck(selectedPiece.myTeam));

            if (leavesKingInCheck)
                throw new KingDoesntLeaveInCheckException();

            if (selectedPiece.IsItMyFirstGo) selectedPiece.IsItMyFirstGo = false;

            field.PlacePiece(i, j, selectedPiece);
            selectedPiece = null;

            ChangeCurTurn();
            CheckGameStateAfterMove();
        }

        /// <summary>
        /// Ничья, когда ни у одной из команд нет доступного ходы
        /// </summary>
        /// <exception cref="GameOverException"></exception>
        private void DeclareStalemate()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Отобразить поле
        /// </summary>
        public void ShowField()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Проверить, есть ли фигура в "руке"
        /// </summary>
        /// <returns></returns>
        public bool IsPieceChosen()
        {
            if (selectedPiece == null) return false;
            return true;
        }
        //=================

        /// <summary>
        /// Добавить очко в счет команде, съевшей фигуру
        /// </summary>
        /// <param name="sender">поле field этого класса</param>
        /// <param name="args">EatenArgs</param>
        private void AddScoreToTeam(object sender, EventArgs args)
        {
            var eaten = (EatenArgs)args;
            eaten.HasEaten.myTeam.IncreaseScore();
        }
        /// <summary>
        /// Сменить currentTurn
        /// </summary>
        private void ChangeCurTurn()
        {
            currentTurn = currentTurn == team1 ? team2 : team1;
        }
        /// <summary>
        /// Показать победителя
        /// </summary>
        /// <param name="sender">Команда победителя</param>
        /// <param name="a">Параметры WinArgs</param>
        /// <exception cref="GameOverException"></exception>
        private void ShowWinner(object sender, EventArgs a)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Найти фигуру, которая атакует короля переданной команды (вызывается когда происходит событие iWon у команды)
        /// </summary>
        /// <param name="kingTeam">Команда короля</param>
        /// <returns>Фигура, атакующая короля</returns>
        /// <exception cref="InvalidOperationException"></exception>
        private ChessPiece FindPieceAttackingKing(Team kingTeam)
        {
            var king = field.FindKing(kingTeam);
            if (king == null) throw new InvalidOperationException("Король не найден");

            foreach (var piece in field.AllPieces)
            {
                if (piece.myTeam.id == kingTeam.id) continue;
                if (piece.AttacksSquare(king.currentSquare, field)) return piece;
            }
            throw new InvalidOperationException("Мат объявлен, но никто не бьёт короля");
        }

        /// <summary>
        /// Сделать запрос ничьей
        /// </summary>
        /// <exception cref="GameOverException"></exception>
        private void DeclareADraw()
        {
            throw new NotImplementedException();
        }
        
    }
}
