using Chess.Factories;
using Chess.General;
using Chess;
using System.Collections.Generic;
using System.Drawing;
using System;
using ApplicationLab6.Models.GameLogic.Chess.EventArguments;


namespace ApplicationLab6.Models.GameLogic
{
    internal class GameModel
    {
        public event EventHandler<GameOverArgs> GameOver;

        private readonly Game _game;

        public GameModel()
        {
            _game = GameGetter.GetMainGame();
            _game.GameOver += (sender, e) => GameOver?.Invoke(this, e);
        }

        public char[,] GetFieldState()
        {
            char[,] res = new char[8, 8];

            var tmp = _game.field.GetField();

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    var piece = tmp[i, j].storagedPiece;

                    if (piece != null) res[i, j] = piece.mySymbol;
                    else res[i, j] = '+';
                    
                }
            }

            return res;
        }

        public Color[,] GetColoredBoard()
        {
            return _game.GetColouredBoard();
        }

        //public void GrabPiece(int i, int j)
        //{
        //    _game.SelectPiece(i, j);
        //}

        //public void PlacePiece(int i, int j)
        //{
        //    _game.ReplacePiece(i, j);
        //}

        public void DoAction(int i, int j)
        {
            if (_game.IsPieceChosen())
            {
                _game.ReplacePiece(i, j);
            }
            else
            {
                _game.SelectPiece(i, j);
            }
        }

        public void CancelMove()
        {
            _game.CancelMove();
        }

        public Color GetCurTeamColor()
        {
            return _game.currentTurn.teamColor;
        }



    }
}
