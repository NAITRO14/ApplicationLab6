using ApplicationLab6.Fatories.Forms;
using ApplicationLab6.Fatories.Presenters;
using ApplicationLab6.Presenters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApplicationLab6
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //factories
            var guessResultPresenterFactory = new GuessResultPresenterFactory();
            var workWithArraysPresenterFactory = new WorkWithArraysPresenterFactory();
            var gamePresenterFactory = new GamePresenterFactory();

            //basic setup
            var mainForm = new MainForm();

            var navigator = new Navigator(mainForm, guessResultPresenterFactory, workWithArraysPresenterFactory, gamePresenterFactory);
            var presenter = new MainFormPresenter(navigator, mainForm);

            Application.Run(presenter._mainForm);
        }
    }
}
