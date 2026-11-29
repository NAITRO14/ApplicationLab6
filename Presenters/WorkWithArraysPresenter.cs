using ApplicationLab6.Models;
using ApplicationLab6.Views;

namespace ApplicationLab6.Presenters
{
    internal class WorkWithArraysPresenter
    {
        private readonly Navigator _navigator;
        public readonly WorkWithArraysView _view;
        private readonly WorkWhithArraysModel _model;

        public WorkWithArraysPresenter(Navigator navigator, WorkWithArraysView view)
        {
            _navigator = navigator;
            _view = view;

            _model = new WorkWhithArraysModel();
        }


    }
}
