using ApplicationLab6.EventArguments;
using ApplicationLab6.Views;
using ApplicationLab6.Models;
using System;
using System.Windows.Forms;

namespace ApplicationLab6.Presenters
{
    /// <summary>
    /// Представление главной формы
    /// </summary>
    internal class GuessResultFormPresenter 
    {
        private readonly Navigator _navigator;
        public readonly GuessResultView _view;
        private readonly GuessResultModel _model;

        public GuessResultFormPresenter(Navigator navigator, GuessResultView guessResult)
        {
            _navigator = navigator;
            _view = guessResult;
            _model = new GuessResultModel();

            _view.SetFunctionText(_model.FuncText);

            _view.CheckRequired += CheckTheAnswer;
            _view.SetArgumentsRequired += SetArguments;
            _view.FormClosing += (sender, e) => _navigator.ToMainForm();
            _view.NeedToShowRigthAnswer += ShowRightAnswer;
            _view.SetAttemptsRequired += SetMaxAttempts;
            _view.TimeIsUp += EndGame;
        }

        private void EndGame(object sender, EventArgs e)
        {
            _view.ShowMessage("Время вышло, вы не успели дать ответ.", "Игра окончена", false);
            _view.Close();
        }

        private void SetMaxAttempts(object sender, CheckAnswerArguments e)
        {
            _model.MaxAttempts = e.MaxAttempts;
        }

        private void ShowRightAnswer(object sender, EventArgs e)
        {
            double ra = _model.RigthAnswer;

            if (ra != 0)
            {
                _view.ShowMessage($"Правильный ответ: {ra}", "Подсказка", false);
            }
        }

        private void SetArguments(object sender, CheckAnswerArguments e)
        {
            try
            {
                _model.SetArguments(e.Aarg, e.Barg);
                _view.ShowMessage("Значения установлены", "Уведомление", false);

                if(_model.MaxAttempts == 0) 
                {
                    _view.ShowMessage("Вы не выбрали количество попыток. Выберете его из списка, затем нажмите \"Принять\"", "Уведомление", false);
                    return;
                }

                _view.SwitchEnabled();
                _view.StartTimer();
            }
            catch (DivideByZeroException)
            {
                _view.ShowMessage("Знаменатель оказался равным нулю, попробуйте другие значения A и B", "Ошибка ввода", true);
            }
            catch (FormatException)
            {
                _view.ShowMessage("Подкоренное оказалось отрицательным, попробуйте другие значения A и B", "Ошибка ввода", true);
            }
            catch (ArgumentException er)
            {
                _view.ShowMessage(er.Message, "Ошибка ввода", true);
            }
        }

        private void CheckTheAnswer(object sender, CheckAnswerArguments e)
        {
            if (_model.IsAnswerCorrect(e.UsersAnswer))
            {
                _view.StopTimer();
                _view.ShowMessage("Верно! Вы угадали.", "Ответ пользователя", false);
                _view.Close();
            }
            else
            {
                _view.ShowMessage($"Неверно! У вас осталось {_model.AttemptsLeft}/{_model.MaxAttempts} попыток", "Ответ пользователя", false);

                if (_model.AttemptsLeft == 0)
                {
                    _view.ShowMessage("К сожалению, вы не справились с решением задачи!", "Ответ пользователя", false);
                    _view.Close(); // выйдем на главную автоматически
                }
            }
            
        }
    }
}
