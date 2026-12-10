using ApplicationLab6.Presenters;
using ApplicationLab6.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.Fatories.Forms
{
    internal class WorkWithArraysPresenterFactory
    {
        public WorkWithArraysPresenter Create(Navigator navigator)
        {
            return new WorkWithArraysPresenter(navigator, new WorkWithArraysView());
        }
    }
}
