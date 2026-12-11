using ApplicationLab6.EventArguments;
using ApplicationLab6.Models.GameLogic.Chess.EventArguments;
using Chess;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Remoting.Channels;
using System.Windows.Forms;

namespace ApplicationLab6.Views
{
    public partial class GameFormView : Form
    {
        public event EventHandler NeedToUpdateDataOnField;
        public event EventHandler<GameEventArgs> NeedAnAction;
        public event EventHandler NeedToCancelMove;
        //==========
        private VisualFieldSquareInterface[,] _buttons;
        public GameFormView()
        {
            InitializeComponent();

            CancelMoveButton.Click += (sender, e) => NeedToCancelMove?.Invoke(this, EventArgs.Empty);
        }

        public void SwitchMenuButtonsState()
        {
            CancelMoveButton.Enabled = !CancelMoveButton.Enabled;
        }

        public void PaintBoard(Color[,] colouredBoard, Color curTeamColor)
        {
            Color lastColor = Color.LightGray;
            for (int i = 0; i < colouredBoard.GetLength(0); i++)
            {
                for (int j = 0; j < colouredBoard.GetLength(1); j++)
                {
                    _buttons[i, j].ForeColor = colouredBoard[i, j];

                    _buttons[i, j].BackColor = lastColor;
                    SwitchColor(ref lastColor);
                }
                SwitchColor(ref lastColor);
            }

            TeamBarColor.BackColor = curTeamColor;
        }

        private void SwitchColor(ref Color clr)
        {
            if (clr == Color.LightGray) clr = Color.Gray;
            else clr = Color.LightGray;
        }

        internal void InitGameField()
        {
            int startX = 5, startY = 5;
            int width = 40, height = 40, space = 5;

            _buttons = new VisualFieldSquareInterface[8, 8];

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    int x = startX + j * (width + space);
                    int y = startY + i * (height + space);

                    _buttons[i, j] = new VisualFieldSquareInterface(i, j)
                    {
                        Size = new Size(width, height),
                        Location = new Point(x, y),
                        Font = new Font(new FontFamily("Microsoft Sans Serif"), 18)

                    };

                    _buttons[i, j].Click += ActionOnField;

                    ColouredFrame.Controls.Add(_buttons[i, j]);
                }
            }

            NeedToUpdateDataOnField?.Invoke(this, EventArgs.Empty);
        }

        private void ActionOnField(object sender, EventArgs e)
        {
            if (!(sender is VisualFieldSquareInterface)) throw new ArgumentException("Не тот сендер");
            var square = (VisualFieldSquareInterface)sender;

            var args = new GameEventArgs(square.I, square.J);

            NeedAnAction?.Invoke(this, args);
        }

        public void UpdateDataOnField(char[,] field)
        {
            for(int i = 0; i < field.GetLength(0); i++)
            {
                for(int j = 0; j < field.GetLength(1); j++)
                {
                    _buttons[i, j].Text = Convert.ToString(field[i, j]);
                }
            }

        }

        public void GameOver(GameOverArgs e)
        {
            MessageBox.Show($"Игра Окончена, победила команда {e.TeamID}, цвет - {e.TeamColor.Name}");
            Close();
        }

        public void ShowMessage(string text)
        {
            MessageBox.Show(text, "Игра", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
