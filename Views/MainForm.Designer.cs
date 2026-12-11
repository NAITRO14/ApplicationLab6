namespace ApplicationLab6
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.GuessResultButton = new System.Windows.Forms.Button();
            this.WorkWithArrayButton = new System.Windows.Forms.Button();
            this.GameButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // GuessResultButton
            // 
            this.GuessResultButton.Location = new System.Drawing.Point(78, 105);
            this.GuessResultButton.Name = "GuessResultButton";
            this.GuessResultButton.Size = new System.Drawing.Size(239, 94);
            this.GuessResultButton.TabIndex = 0;
            this.GuessResultButton.Text = "Угадать значение функции";
            this.GuessResultButton.UseVisualStyleBackColor = true;
            this.GuessResultButton.Click += new System.EventHandler(this.ToGuessAnswerForm);
            // 
            // WorkWithArrayButton
            // 
            this.WorkWithArrayButton.Location = new System.Drawing.Point(463, 513);
            this.WorkWithArrayButton.Name = "WorkWithArrayButton";
            this.WorkWithArrayButton.Size = new System.Drawing.Size(239, 94);
            this.WorkWithArrayButton.TabIndex = 1;
            this.WorkWithArrayButton.Text = "Работа с массивом";
            this.WorkWithArrayButton.UseVisualStyleBackColor = true;
            this.WorkWithArrayButton.Click += new System.EventHandler(this.ToWorkWithArrayForm);
            // 
            // GameButton
            // 
            this.GameButton.Location = new System.Drawing.Point(802, 105);
            this.GameButton.Name = "GameButton";
            this.GameButton.Size = new System.Drawing.Size(239, 94);
            this.GameButton.TabIndex = 2;
            this.GameButton.Text = "Шахматы";
            this.GameButton.UseVisualStyleBackColor = true;
            this.GameButton.Click += new System.EventHandler(this.ToGameForm);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1174, 729);
            this.Controls.Add(this.GameButton);
            this.Controls.Add(this.WorkWithArrayButton);
            this.Controls.Add(this.GuessResultButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button GuessResultButton;
        private System.Windows.Forms.Button WorkWithArrayButton;
        private System.Windows.Forms.Button GameButton;
    }
}

