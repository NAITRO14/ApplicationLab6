using ApplicationLab6.Models.WorkWithArrays;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApplicationLab6.Models
{
    internal class WorkWhithArraysModel
    {
        private ArrayInterface _array;
        /// <summary>
        /// Возвращает копию хранимого в интерфейсе массива
        /// </summary>
        public int[] Array
        { 
            get
            {
                return _array.Array;
            }
        }

        public void SetLength(string LengthText)
        {
            int tmpL;
            if (!int.TryParse(LengthText, out tmpL)) throw new ArgumentException("Неверный формат числа");

            _array = new ArrayInterface(tmpL);
        }

        public int[] GetRandomisedArray()
        {
            _array.FillRandom();

            return Array;
        }

        public void SetNewArray(ArrayInterface NewArray)
        {
            _array = NewArray;
        }
        
        public void Sort()
        {
            _array.CocktailSort();
        }
    }
}
