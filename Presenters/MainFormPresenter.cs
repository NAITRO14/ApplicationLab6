using ApplicationLab6.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.Presenters
{
    internal class MainFormPresenter
    {
        private readonly Navigator _navigator;
        public readonly MainForm _mainForm;

        public MainFormPresenter(Navigator navigator, MainForm mainForm)
        {
            _navigator = navigator;
            _mainForm = mainForm;

            _mainForm.ToGuessAnswerFormButtonPressed += ToGuessResultForm;
            _mainForm.ToWorkWithArraysButtonPressed += ToWorkWithArraysForm;
            _mainForm.ToGameFormButtonPressed += ToGameForm;
        }

        private void ToWorkWithArraysForm(object sender, EventArgs e)
        {
            _navigator.ShowWorkWithArraysForm();
        }

        private void ToGuessResultForm(object sender, EventArgs e)
        {
            _navigator.ShowGuessAnswerFrom();
        }

        private void ToGameForm(object sender, EventArgs e)
        {
            _navigator.ShowGameForm();
        }


    }
}
