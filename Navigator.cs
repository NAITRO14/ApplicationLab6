using ApplicationLab6.Fatories.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApplicationLab6
{
    /// <summary>
    /// Класс, осуществляющий переключене форм
    /// </summary>
    internal class Navigator
    {
        private readonly GuessResultFormPresenterFactory _guessResultFormPresenterFactory;
        private readonly WorkWithArraysPresenterFactory _workWithArraysPresenterFactory;
        private Form _currentForm;
        private MainForm _mainForm;

        public Navigator(MainForm mainForm, GuessResultFormPresenterFactory GuessResultFormPresenterFactory, 
            WorkWithArraysPresenterFactory workWithArraysPresenterFactory  )
        {
            _guessResultFormPresenterFactory = GuessResultFormPresenterFactory;
            _currentForm = mainForm;
            _mainForm = mainForm;
            this._workWithArraysPresenterFactory = workWithArraysPresenterFactory;
        }

        public void ShowWorkWithArraysForm()
        {
            _currentForm.Hide();

            var presenter = _workWithArraysPresenterFactory.Create(this);
            _currentForm = presenter._view;

            presenter._view.Show();
        }

        public void ShowGuessAnswerFrom()
        {
            _currentForm.Hide();

            var presenter = _guessResultFormPresenterFactory.Create(this);
            _currentForm = presenter._view;

            presenter._view.Show();
        }

        public void ToMainForm()
        {
            _mainForm.Show();
            _currentForm = _mainForm;
        }

    }
}
