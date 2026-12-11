using ApplicationLab6.EventArguments;
using System;
using System.Windows.Forms;

namespace ApplicationLab6.Views
{
    public partial class GuessResultView : Form
    {
        private int secCount = 0;
        private int maxSecCount = 30;

        public event EventHandler<CheckAnswerArguments> CheckRequired; 
        public event EventHandler<CheckAnswerArguments> SetArgumentsRequired;
        public event EventHandler<CheckAnswerArguments> SetAttemptsRequired;
        public event EventHandler NeedToShowRigthAnswer;
        public event EventHandler TimeIsUp;

        public GuessResultView()
        {
            InitializeComponent();

            CheckButton.Click += CheckAnswer;
            SetABButton.Click += SetNewArguments;
            SetAttemptsButton.Click += SetAttempts;

            timer1.Interval = 1_000;
            timer1.Tick += OnTick;

            TimeBar.Maximum = maxSecCount;
            TimeBar.Minimum = 0;
            TimeBar.Value = maxSecCount;

            for (int i = 0; i < 10; i++)
            {
                HowManyAttemptsComboBox.Items.Add((i+1).ToString());
            }
        }

        private void SetAttempts(object sender, EventArgs e)
        {
            ShowMessage("Попытки установлены", "Уведомление", false);
            SetAttemptsRequired?.Invoke(this, new CheckAnswerArguments(HowManyAttemptsComboBox.SelectedIndex + 1));
        }

        private void OnTick(object sender, EventArgs e)
        {
            secCount++;

            TimeBar.Value--;
            TimeLabel.Text = (maxSecCount - secCount).ToString() + " сек.";
            if (secCount + 1 > maxSecCount)
            {
                timer1.Stop();
                TimeIsUp?.Invoke(this, EventArgs.Empty);
            }
        }

        public void StartTimer() { timer1.Start(); }
        public void StopTimer() { timer1.Stop(); }

        private void SetNewArguments(object sender, EventArgs e)
        {
            SetArgumentsRequired?.Invoke(this, new CheckAnswerArguments(InputALabel.Text, InputBLabel.Text));

        }
        public void SwitchEnabled()
        {
            HowManyAttemptsComboBox.Enabled = !HowManyAttemptsComboBox.Enabled;
            SetAttemptsButton.Enabled = !SetAttemptsButton.Enabled;

            InputALabel.Enabled = !InputALabel.Enabled;
            InputBLabel.Enabled = !InputBLabel.Enabled;
            SetABButton.Enabled = !SetABButton.Enabled;

            InputTextBox.Enabled = !InputTextBox.Enabled;
            CheckButton.Enabled = !CheckButton.Enabled;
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

        /// <summary>
        /// Задать текст, отображающий функцию, на форме
        /// </summary>
        /// <param name="text"></param>
        public void SetFunctionText(string text)
        {
            FunctionTextLabel.Text = text;
        }

        private void CheckAnswer(object sender, EventArgs e)
        {
            CheckRequired?.Invoke(this, new CheckAnswerArguments(InputTextBox.Text));
        }

        private void FunctionTextLabel_Click(object sender, EventArgs e)
        {
            NeedToShowRigthAnswer?.Invoke(this, EventArgs.Empty);
        }
    }
}
