namespace ApplicationLab6.Views
{
    partial class WorkWithArraysView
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
            this.ArraysLengthTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SetInputedLength = new System.Windows.Forms.Button();
            this.SetStandartLength = new System.Windows.Forms.Button();
            this.RandomiseArrayButton = new System.Windows.Forms.Button();
            this.ArrayView = new System.Windows.Forms.DataGridView();
            this.SortButton = new System.Windows.Forms.Button();
            this.HighlightMaxButton = new System.Windows.Forms.Button();
            this.HighlightMinButton = new System.Windows.Forms.Button();
            this.ShowAvgButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ArrayView)).BeginInit();
            this.SuspendLayout();
            // 
            // ArraysLengthTextBox
            // 
            this.ArraysLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ArraysLengthTextBox.Location = new System.Drawing.Point(17, 37);
            this.ArraysLengthTextBox.Name = "ArraysLengthTextBox";
            this.ArraysLengthTextBox.Size = new System.Drawing.Size(200, 38);
            this.ArraysLengthTextBox.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Размер массива";
            // 
            // SetInputedLength
            // 
            this.SetInputedLength.Location = new System.Drawing.Point(223, 12);
            this.SetInputedLength.Name = "SetInputedLength";
            this.SetInputedLength.Size = new System.Drawing.Size(200, 75);
            this.SetInputedLength.TabIndex = 2;
            this.SetInputedLength.Text = "Задать введенное";
            this.SetInputedLength.UseVisualStyleBackColor = true;
            // 
            // SetStandartLength
            // 
            this.SetStandartLength.Location = new System.Drawing.Point(429, 12);
            this.SetStandartLength.Name = "SetStandartLength";
            this.SetStandartLength.Size = new System.Drawing.Size(200, 75);
            this.SetStandartLength.TabIndex = 3;
            this.SetStandartLength.Text = "Задать по умолчанию";
            this.SetStandartLength.UseVisualStyleBackColor = true;
            // 
            // RandomiseArrayButton
            // 
            this.RandomiseArrayButton.Enabled = false;
            this.RandomiseArrayButton.Location = new System.Drawing.Point(17, 93);
            this.RandomiseArrayButton.Name = "RandomiseArrayButton";
            this.RandomiseArrayButton.Size = new System.Drawing.Size(300, 75);
            this.RandomiseArrayButton.TabIndex = 4;
            this.RandomiseArrayButton.Text = "Запонить массив случайными числами";
            this.RandomiseArrayButton.UseVisualStyleBackColor = true;
            // 
            // ArrayView
            // 
            this.ArrayView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ArrayView.Location = new System.Drawing.Point(813, 12);
            this.ArrayView.Name = "ArrayView";
            this.ArrayView.RowHeadersWidth = 82;
            this.ArrayView.RowTemplate.Height = 33;
            this.ArrayView.Size = new System.Drawing.Size(349, 705);
            this.ArrayView.TabIndex = 5;
            // 
            // SortButton
            // 
            this.SortButton.Enabled = false;
            this.SortButton.Location = new System.Drawing.Point(12, 273);
            this.SortButton.Name = "SortButton";
            this.SortButton.Size = new System.Drawing.Size(200, 75);
            this.SortButton.TabIndex = 6;
            this.SortButton.Text = "Отсортировать";
            this.SortButton.UseVisualStyleBackColor = true;
            // 
            // HighlightMaxButton
            // 
            this.HighlightMaxButton.Enabled = false;
            this.HighlightMaxButton.Location = new System.Drawing.Point(12, 354);
            this.HighlightMaxButton.Name = "HighlightMaxButton";
            this.HighlightMaxButton.Size = new System.Drawing.Size(200, 75);
            this.HighlightMaxButton.TabIndex = 7;
            this.HighlightMaxButton.Text = "Выделить максимальное";
            this.HighlightMaxButton.UseVisualStyleBackColor = true;
            // 
            // HighlightMinButton
            // 
            this.HighlightMinButton.Enabled = false;
            this.HighlightMinButton.Location = new System.Drawing.Point(12, 435);
            this.HighlightMinButton.Name = "HighlightMinButton";
            this.HighlightMinButton.Size = new System.Drawing.Size(200, 75);
            this.HighlightMinButton.TabIndex = 8;
            this.HighlightMinButton.Text = "Выделить минимальное";
            this.HighlightMinButton.UseVisualStyleBackColor = true;
            // 
            // ShowAvgButton
            // 
            this.ShowAvgButton.Enabled = false;
            this.ShowAvgButton.Location = new System.Drawing.Point(12, 516);
            this.ShowAvgButton.Name = "ShowAvgButton";
            this.ShowAvgButton.Size = new System.Drawing.Size(200, 75);
            this.ShowAvgButton.TabIndex = 9;
            this.ShowAvgButton.Text = "Посчитать среднее";
            this.ShowAvgButton.UseVisualStyleBackColor = true;
            // 
            // WorkWithArraysView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1174, 729);
            this.Controls.Add(this.ShowAvgButton);
            this.Controls.Add(this.HighlightMinButton);
            this.Controls.Add(this.HighlightMaxButton);
            this.Controls.Add(this.SortButton);
            this.Controls.Add(this.ArrayView);
            this.Controls.Add(this.RandomiseArrayButton);
            this.Controls.Add(this.SetStandartLength);
            this.Controls.Add(this.SetInputedLength);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ArraysLengthTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "WorkWithArraysView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WorkWithArrays";
            ((System.ComponentModel.ISupportInitialize)(this.ArrayView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox ArraysLengthTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button SetInputedLength;
        private System.Windows.Forms.Button SetStandartLength;
        private System.Windows.Forms.Button RandomiseArrayButton;
        private System.Windows.Forms.DataGridView ArrayView;
        private System.Windows.Forms.Button SortButton;
        private System.Windows.Forms.Button HighlightMaxButton;
        private System.Windows.Forms.Button HighlightMinButton;
        private System.Windows.Forms.Button ShowAvgButton;
    }
}