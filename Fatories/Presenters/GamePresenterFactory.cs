using ApplicationLab6.Presenters;
using ApplicationLab6.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.Fatories.Presenters
{
    internal class GamePresenterFactory
    {
        public GameFormPresenter Create(Navigator navigator)
        {
            return new GameFormPresenter(navigator, new GameFormView());
        }
    }
}
