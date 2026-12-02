using System;
using System.Data;

namespace ApplicationLab6.Models
{
    /// <summary>
    /// Функционал кейса для подсчета функции
    /// </summary>
    internal class GuessResultModel
    {
        public double A { get; private set; } = 0;
        public double B { get; private set; } = 0;
        public double RigthAnswer { get; private set; }

        private int _maxAttempts;
        public int MaxAttempts 
        {
            get => _maxAttempts;
            set
            {
                _maxAttempts = value;
                AttemptsLeft = _maxAttempts;
            }
        }
        public int AttemptsLeft { get; private set; }
        public string FuncText { get; private set; } = "f(a, b) = √((sin²(a) + cos³(b)) \\ (sin³(a) + cos²(b)) )";

        /// <summary>
        /// Установка А и Б
        /// </summary>
        /// <param name="_a"></param>
        /// <param name="_b"></param>
        /// <exception cref="ArgumentException"></exception>
        public void SetArguments(string _a, string _b)
        {
            double tmpA = -1;
            if (!double.TryParse(_a, out tmpA)) throw new ArgumentException("Неверный формат А");

            double tmpB = -1;
            if (!double.TryParse(_b, out tmpB)) throw new ArgumentException("Неверный формат B");

            A = tmpA;
            B = tmpB;

            try
            {
                RigthAnswer = Math.Round(ToCalculateFunc(), 2);
            }
            catch (DivideByZeroException)
            {
                A = 0;
                B = 0;
                throw;
            }
            catch (FormatException)
            {
                A = 0;
                B = 0;
                throw;
            }
        }
        /// <summary>
        /// Проверить введенное пользователем число
        /// </summary>
        /// <param name="strAnswer">Ввод пользователя</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public bool IsAnswerCorrect(string strAnswer)
        {
            double tmpAnsw = -1;
            if (!double.TryParse(strAnswer, out tmpAnsw)) throw new ArgumentException("Неверный формат ответа");

            if (tmpAnsw == RigthAnswer) return true;


            if (AttemptsLeft - 1 >= 0) AttemptsLeft--;
          
            return false;
        }

        /// <summary>
        /// Расчитать функцию для заданный А и Б
        /// </summary>
        /// <returns></returns>
        /// <exception cref="DivideByZeroException"></exception>
        /// <exception cref="FormatException"></exception>
        private double ToCalculateFunc()
        {
            double numerator = Math.Pow(Math.Sin(A), 3) - Math.Pow(Math.Cos(B), 2);

            if (numerator == 0d)
            {
                throw new DivideByZeroException("Числитель оказался равным нулю");
            }

            double prevRes = (Math.Pow(Math.Sin(A), 2) + Math.Pow(Math.Cos(B), 3)) / numerator;
            if (prevRes < 0)
            {
                throw new FormatException($"Подкоренное выражение оказалось отрицательным: {Math.Round(prevRes, 2)}");
            }

            double res = Math.Sqrt(prevRes);
            return res;
        }
    }
}
