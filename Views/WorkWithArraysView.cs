using ApplicationLab6.EventArguments;
using ApplicationLab6.Models.WorkWithArrays;
using System;
using System.Drawing;
using System.Runtime.Remoting.Channels;
using System.Windows.Forms;

namespace ApplicationLab6.Views
{
    public partial class WorkWithArraysView : Form
    {
        public int StandartSize { get; private set; } = 10;
        private bool HasBeenFilled = false;

        public event EventHandler<WorkWithArraysArguments> SetLengthButtonClicked;
        public event EventHandler RandomiseButtonClicked;
        public event EventHandler<WorkWithArraysArguments> DataOnFormChacnged;
        public event EventHandler SortButtonClicked;

        //====================
        private event EventHandler<WorkWithArraysArguments> HLButtonClicked;

        public WorkWithArraysView()
        {
            InitializeComponent();

            SetInputedLength.Click += (sender, e) => SetLengthButtonClicked?.Invoke(this, new WorkWithArraysArguments(ArraysLengthTextBox.Text));
            SetStandartLength.Click += (sender, e) => SetLengthButtonClicked?.Invoke(this, new WorkWithArraysArguments(StandartSize.ToString()));
            RandomiseArrayButton.Click += OnRandomiseArray;

            SortButton.Click += (sender, e) => SortButtonClicked.Invoke(this, EventArgs.Empty);
            //Где n1 - число получаемое из ArrayView, n2 - максимальное\минимальное число
            HighlightMaxButton.Click += (sender, e) => HLButtonClicked?.Invoke(this, new WorkWithArraysArguments((n1, n2) => n1 > n2, int.MinValue));
            HighlightMinButton.Click += (sender, e) => HLButtonClicked?.Invoke(this, new WorkWithArraysArguments((n1, n2) => n1 < n2, int.MaxValue));
            HLButtonClicked += OnHighLightButtonClicked;

            ShowAvgButton.Click += OnAvgButtonClicked;

            ArrayView.Columns.Add("№ Элемента", "Элемент");
        }

        private void OnAvgButtonClicked(object sender, EventArgs e)
        {
            double avg = 0;

            var shrt = ArrayView.Rows;
            for (int i = 0; i < shrt.Count - 1; i ++)
            {
                avg += Convert.ToInt32(shrt[i].Cells[0].Value);
            }

            ShowMessage($"Среднее арифметическое: {avg / shrt.Count - 1}", "Результат работы", false);
        }

        private void OnRandomiseArray(object sender, EventArgs e)
        {
            RandomiseButtonClicked?.Invoke(this, EventArgs.Empty);

            if (!HasBeenFilled)
            {
                HasBeenFilled = true;

                SortButton.Enabled = true;
                HighlightMaxButton.Enabled = true;
                HighlightMinButton.Enabled = true;
                ShowAvgButton.Enabled = true;
            }
        }

        /// <summary>
        /// Выделить максимальный цветом.
        /// Принимает аргументы с делегатом, откуда берет сравнение
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnHighLightButtonClicked(object sender, WorkWithArraysArguments e)
        {
            int maxInd = -1; int max = e.Limit; int tmp;
            for (int i = 0; i < ArrayView.Rows.Count - 1; i++)
            {
                tmp = Convert.ToInt32(ArrayView.Rows[i].Cells[0].Value);
                if (e.Comparer(tmp, max))
                {
                    max = tmp;
                    maxInd = i;
                }
            }
            if (maxInd == -1) return;

            ArrayView.Rows[maxInd].Cells[0].Style.BackColor = e.HighlightingColor;
        }

        private void ArrayView_OnDataChenged(object sender, DataGridViewCellEventArgs e)
        {

            int Length = ArrayView.RowCount - 1; //из-за клетки для ввода нового
            int[] tmp = new int[Length];

            for (int i = 0; i < Length; i++)
            {
                tmp[i] = Convert.ToInt32(ArrayView.Rows[i].Cells[0].Value);

                ArrayView.Rows[i].Cells[0].Style.BackColor = Color.White;
            }

            DataOnFormChacnged?.Invoke(this, new WorkWithArraysArguments(new ArrayInterface(tmp)));
        }

        public void DisableButs()
        {
            SetInputedLength.Enabled = false;
            SetStandartLength.Enabled = false;

            ArraysLengthTextBox.Enabled = false;
            RandomiseArrayButton.Enabled = true;
        }

        /// <summary>
        /// Выведит сообщение через MessageBox
        /// </summary>
        /// <param name="message">Сообщение</param>
        /// <param name="caption">Заголовок</param>
        /// <param name="type">Тип: 1 - ошибка, 0 - обычное сообщение</param>
        public void ShowMessage(string message, string caption, bool type)
        {
            if (type)
            {
                MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }

        }

        public void SetData(int[] ar)
        {
            ArrayView.CellValueChanged -= ArrayView_OnDataChenged;
            ArrayView.Rows.Clear();

            int ind = 0;
            for (int i = 0; i < ar.Length; i++)
            {
                ind = ArrayView.Rows.Add();

                ArrayView.Rows[ind].SetValues(ar[i].ToString());
            }

            ArrayView.CellValueChanged += ArrayView_OnDataChenged;
        }

    }
}
