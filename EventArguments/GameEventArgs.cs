using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.EventArguments
{
    public class GameEventArgs : EventArgs
    {
        public int I { get; private set; }
        public int J { get; private set; }

        public GameEventArgs(int i, int j)
        {
            I = i;
            J = j;
        }
    }
}
