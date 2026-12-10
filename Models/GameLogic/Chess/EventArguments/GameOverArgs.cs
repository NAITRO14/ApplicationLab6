using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.Models.GameLogic.Chess.EventArguments
{
    public class GameOverArgs : EventArgs
    {
        public int TeamID { get; private set; }
        public Color TeamColor { get; private set; }

        public GameOverArgs(int teamId, Color teamColor)
        {
            TeamID = teamId;
            TeamColor = teamColor;
        }
    }
}
