using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApplicationLab6
{
    public partial class MainForm : Form
    {
        public event EventHandler ToGuessAnswerFormButtonPressed;
        public event EventHandler ToWorkWithArraysButtonPressed;
        public EventHandler ToGameFormButtonPressed;
        public MainForm()
        {
            InitializeComponent();
        }

        private void ToGuessAnswerForm(object sender, EventArgs e)
        {
            ToGuessAnswerFormButtonPressed?.Invoke(this, EventArgs.Empty);
        }

        private void ToWorkWithArrayForm(object sender, EventArgs e)
        {
            ToWorkWithArraysButtonPressed?.Invoke(this, EventArgs.Empty);
        }

        private void ToGameForm(object sender, EventArgs e)
        {
            ToGameFormButtonPressed?.Invoke(this, EventArgs.Empty);
        }
    }
}
