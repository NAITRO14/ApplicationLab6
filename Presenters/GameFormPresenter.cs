using ApplicationLab6.EventArguments;
using ApplicationLab6.Models.GameLogic;
using ApplicationLab6.Models.GameLogic.Chess.EventArguments;
using ApplicationLab6.Views;
using Chess.Exeptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.Presenters
{
    internal class GameFormPresenter
    {
        private readonly Navigator _navigator;
        public readonly GameFormView _view;
        private readonly GameModel _model;

        public GameFormPresenter(Navigator navigator, GameFormView view)
        {
            _navigator = navigator;
            _view = view;
            _model = new GameModel();

            _view.FormClosing += (sender, e) => _navigator.ToMainForm();

            _view.NeedAnAction += DoAction;
            _view.NeedToUpdateDataOnField += UpdateData;
            _view.NeedToCancelMove += (sender, e) => { _model.CancelMove(); UpdateData(this, EventArgs.Empty); _view.SwitchMenuButtonsState(); };

            _model.GameOver += (sender, e) => { UpdateData(this, EventArgs.Empty); _view.GameOver(e); };

            _view.InitGameField();
            CallPaint();
        }


        private void CallPaint()
        {
            _view.PaintBoard(_model.GetColoredBoard(), _model.GetCurTeamColor());
        }

        private void DoAction(object sender, GameEventArgs e)
        {
            try
            {
                _model.DoAction(e.I, e.J);
            }
            catch (ThereIsNoPieceException)
            {
                _view.ShowMessage("В этой клетке нет фигуры");
            }
            catch (ThereIsAnotherTeamTurnException)
            {
                _view.ShowMessage("Сейчас ход другой команды");
            }
            catch (ThereIsNoSquaresToGoException)
            {
                _view.ShowMessage("У выбранной фигуры нет клеток для хода");
            }
            catch (PieceCantGoThereException)
            {
                _view.ShowMessage("Фигура не может попасть в эту клетку из текущей позиции");
            }
            UpdateData(this, EventArgs.Empty);

            _view.SwitchMenuButtonsState();

            //_view.PaintWaySquares(way);
        }

        private void UpdateData(object sender, EventArgs e)
        {
            _view.UpdateDataOnField(_model.GetFieldState());
            CallPaint();
        }
    }
}
