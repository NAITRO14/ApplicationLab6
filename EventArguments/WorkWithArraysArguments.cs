using ApplicationLab6.Models.WorkWithArrays;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.EventArguments
{
    public class WorkWithArraysArguments : EventArgs
    {
        public string LengthText { get; private set; }

        public ArrayInterface ArrayInterf { get; private set; }

        public delegate bool Compare(int n1, int n2);
        public Compare Comparer { get; private set; }
        public int Limit { get; private set; }
        public Color HighlightingColor { get; private set; }

        public WorkWithArraysArguments(string line) { LengthText = line; }
        public WorkWithArraysArguments(ArrayInterface ar) { ArrayInterf = ar; }

        /// <summary>
        /// Конструктор для кнопок выделения максимума\винимума
        /// </summary>
        /// <param name="_cmp">Как сравнить(лямбда выражение типа (n1, n2) => n1 >\< n2),
        /// где n1 - число, полученное из перебора ArrayView, n2 - максимальное\минимальное число
        /// </param>
        /// <param name="_limit">Предел, нужен для поиска минима или максимума.
        /// Чтобы найти максимум, лучше передать int.MinValue, для минимума - int.MaxValue
        /// </param>
        /// <exception cref="ArgumentException"></exception>
        public WorkWithArraysArguments(Compare _cmp, int _limit) 
        { 
            Comparer = _cmp; 
            Limit = _limit;

            if (_limit > 0) HighlightingColor = Color.Cyan;
            else if (_limit < 0) HighlightingColor = Color.IndianRed;
            else throw new ArgumentException("Был передан предел, равный нулю");
        }
    }
}
