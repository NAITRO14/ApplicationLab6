using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Chess
{
    /// <summary>
    /// Класс с параметрами приложения
    /// </summary>
    internal class GeneralProjectSettings
    {
        public static Color availableSquaresColor { get; set; } = Color.Brown;
        public static Color team1Color { get; set; } = Color.CadetBlue;
        public static Color team2Color { get; set; } = Color.Green;
        public static char emptySquareFiller { get; set; }
        public const int fieldSize = 8;

    }
}
