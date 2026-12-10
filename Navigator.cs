using ApplicationLab6.Fatories.Forms;
using ApplicationLab6.Fatories.Presenters;
using System.Windows.Forms;

namespace ApplicationLab6
{
    /// <summary>
    /// Класс, осуществляющий переключене форм
    /// </summary>
    internal class Navigator
    {
        
        private readonly GuessResultPresenterFactory _guessResultFormPresenterFactory;
        private readonly WorkWithArraysPresenterFactory _workWithArraysPresenterFactory;
        private readonly GamePresenterFactory _gamePresenterFactory;
        private Form _currentForm;
        private MainForm _mainForm;

        public Navigator(MainForm mainForm, GuessResultPresenterFactory guessResultFormPresenterFactory, 
            WorkWithArraysPresenterFactory workWithArraysPresenterFactory, GamePresenterFactory gamePresenterFactory)
        {
            _guessResultFormPresenterFactory = guessResultFormPresenterFactory;
            _gamePresenterFactory = gamePresenterFactory;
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

        public void ShowGameForm()
        {
            _currentForm.Hide();

            var presenter = _gamePresenterFactory.Create(this);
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
