using ApplicationLab6.EventArguments;
using ApplicationLab6.Models;
using ApplicationLab6.Models.WorkWithArrays;
using ApplicationLab6.Views;
using System;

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

            _view.FormClosing += (sender, e) => _navigator.ToMainForm();

            _view.SetLengthButtonClicked += OnLengthSet;
            _view.RandomiseButtonClicked += OnRandomisedArray;
            _view.DataOnFormChacnged += OnModelUpdated;

            _view.SortButtonClicked += OnSortRequested;
        }

        private void OnSortRequested(object sender, EventArgs e)
        {
            _model.Sort();
            _view.SetData(_model.Array);
        }

        private void OnModelUpdated(object sender, WorkWithArraysArguments e)
        {
            _model.SetNewArray(e.ArrayInterf);
        }

        private void OnRandomisedArray(object sender, EventArgs e)
        {
            int[] ar = _model.GetRandomisedArray();

            _view.SetData(ar);
        }

        private void OnLengthSet(object sender, WorkWithArraysArguments e)
        {
            try
            {
                _model.SetLength(e.LengthText);
                _view.ShowMessage("Длинна установлена", "Уведомление", false);
                _view.DisableButs();
                _view.SetData(_model.Array);

            }
            catch (ArgumentException ex)
            {
                _view.ShowMessage(ex.Message, "Ошибка ввода", true);
            }


        }
    }
}
