using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApplicationLab6
{
    internal class VisualFieldSquareInterface : Button
    {
        public int I { get; set; }
        public int J { get; set; }

        public VisualFieldSquareInterface(int _i, int _j)
        {
            I = _i;
            J = _j;
        }
    }
}
