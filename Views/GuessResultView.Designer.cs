namespace ApplicationLab6.Views
{
    partial class GuessResultView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.FunctionTextLabel = new System.Windows.Forms.Label();
            this.InputTextBox = new System.Windows.Forms.TextBox();
            this.CheckButton = new System.Windows.Forms.Button();
            this.InputALabel = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.InputBLabel = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SetABButton = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.TimeBar = new System.Windows.Forms.ProgressBar();
            this.TimeLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SetAttemptsButton = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.HowManyAttemptsComboBox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // FunctionTextLabel
            // 
            this.FunctionTextLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FunctionTextLabel.Location = new System.Drawing.Point(12, 9);
            this.FunctionTextLabel.Name = "FunctionTextLabel";
            this.FunctionTextLabel.Size = new System.Drawing.Size(1150, 75);
            this.FunctionTextLabel.TabIndex = 0;
            this.FunctionTextLabel.Text = "y = f(x)";
            this.FunctionTextLabel.Click += new System.EventHandler(this.FunctionTextLabel_Click);
            // 
            // InputTextBox
            // 
            this.InputTextBox.Enabled = false;
            this.InputTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.InputTextBox.Location = new System.Drawing.Point(21, 419);
            this.InputTextBox.Name = "InputTextBox";
            this.InputTextBox.Size = new System.Drawing.Size(300, 56);
            this.InputTextBox.TabIndex = 1;
            // 
            // CheckButton
            // 
            this.CheckButton.Enabled = false;
            this.CheckButton.Location = new System.Drawing.Point(21, 481);
            this.CheckButton.Name = "CheckButton";
            this.CheckButton.Size = new System.Drawing.Size(250, 75);
            this.CheckButton.TabIndex = 2;
            this.CheckButton.Text = "Проверить";
            this.CheckButton.UseVisualStyleBackColor = true;
            // 
            // InputALabel
            // 
            this.InputALabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.InputALabel.Location = new System.Drawing.Point(21, 278);
            this.InputALabel.Name = "InputALabel";
            this.InputALabel.Size = new System.Drawing.Size(300, 56);
            this.InputALabel.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 250);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "Введите а";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(322, 250);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 25);
            this.label2.TabIndex = 6;
            this.label2.Text = "Введите b";
            // 
            // InputBLabel
            // 
            this.InputBLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.InputBLabel.Location = new System.Drawing.Point(327, 278);
            this.InputBLabel.Name = "InputBLabel";
            this.InputBLabel.Size = new System.Drawing.Size(300, 56);
            this.InputBLabel.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 391);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(693, 25);
            this.label3.TabIndex = 7;
            this.label3.Text = "Введите результат функции для заданных а и b(2 знака после зпт.)";
            // 
            // SetABButton
            // 
            this.SetABButton.Location = new System.Drawing.Point(633, 268);
            this.SetABButton.Name = "SetABButton";
            this.SetABButton.Size = new System.Drawing.Size(250, 75);
            this.SetABButton.TabIndex = 8;
            this.SetABButton.Text = "Принять";
            this.SetABButton.UseVisualStyleBackColor = true;
            // 
            // TimeBar
            // 
            this.TimeBar.Location = new System.Drawing.Point(633, 640);
            this.TimeBar.Name = "TimeBar";
            this.TimeBar.Size = new System.Drawing.Size(500, 65);
            this.TimeBar.TabIndex = 9;
            // 
            // TimeLabel
            // 
            this.TimeLabel.AutoSize = true;
            this.TimeLabel.Location = new System.Drawing.Point(1063, 598);
            this.TimeLabel.Name = "TimeLabel";
            this.TimeLabel.Size = new System.Drawing.Size(59, 25);
            this.TimeLabel.TabIndex = 10;
            this.TimeLabel.Text = "Time";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(796, 554);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(199, 25);
            this.label4.TabIndex = 11;
            this.label4.Text = "Осталось времени";
            // 
            // SetAttemptsButton
            // 
            this.SetAttemptsButton.Location = new System.Drawing.Point(217, 148);
            this.SetAttemptsButton.Name = "SetAttemptsButton";
            this.SetAttemptsButton.Size = new System.Drawing.Size(250, 75);
            this.SetAttemptsButton.TabIndex = 14;
            this.SetAttemptsButton.Text = "Принять";
            this.SetAttemptsButton.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(637, 25);
            this.label5.TabIndex = 13;
            this.label5.Text = "Сколько попыток на отгадывание хотите себе предоставить ?";
            // 
            // HowManyAttemptsComboBox
            // 
            this.HowManyAttemptsComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HowManyAttemptsComboBox.FormattingEnabled = true;
            this.HowManyAttemptsComboBox.Location = new System.Drawing.Point(21, 160);
            this.HowManyAttemptsComboBox.Name = "HowManyAttemptsComboBox";
            this.HowManyAttemptsComboBox.Size = new System.Drawing.Size(121, 39);
            this.HowManyAttemptsComboBox.TabIndex = 15;
            // 
            // GuessResultView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1174, 729);
            this.Controls.Add(this.HowManyAttemptsComboBox);
            this.Controls.Add(this.SetAttemptsButton);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TimeLabel);
            this.Controls.Add(this.TimeBar);
            this.Controls.Add(this.SetABButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.InputBLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.InputALabel);
            this.Controls.Add(this.CheckButton);
            this.Controls.Add(this.InputTextBox);
            this.Controls.Add(this.FunctionTextLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "GuessResultView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GuessResultView";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label FunctionTextLabel;
        private System.Windows.Forms.TextBox InputTextBox;
        private System.Windows.Forms.Button CheckButton;
        private System.Windows.Forms.TextBox InputALabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox InputBLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button SetABButton;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ProgressBar TimeBar;
        private System.Windows.Forms.Label TimeLabel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button SetAttemptsButton;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox HowManyAttemptsComboBox;
    }
}