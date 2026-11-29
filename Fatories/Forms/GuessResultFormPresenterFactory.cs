using ApplicationLab6.Presenters;
using ApplicationLab6.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.Fatories.Forms
{
    /// <summary>
    /// Фабрика представлений главной формы
    /// </summary>
    internal class GuessResultFormPresenterFactory
    {
        /// <summary>
        /// Возвращает собранное представление главной формы
        /// </summary>
        /// <param name="navigator">Класс, осуществляющий переключений форм</param>
        /// <returns>Собранное представление главной формы</returns>
        public GuessResultFormPresenter Create(Navigator navigator)
        {
            return new GuessResultFormPresenter(navigator, new GuessResultView());
        }
    }
}
