namespace ApplicationLab6.Views
{
    partial class GameFormView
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
            this.CancelMoveButton = new System.Windows.Forms.Button();
            this.TeamBarColor = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // CancelMoveButton
            // 
            this.CancelMoveButton.Enabled = false;
            this.CancelMoveButton.Location = new System.Drawing.Point(906, 84);
            this.CancelMoveButton.Name = "CancelMoveButton";
            this.CancelMoveButton.Size = new System.Drawing.Size(256, 75);
            this.CancelMoveButton.TabIndex = 0;
            this.CancelMoveButton.Text = "Отменить ход";
            this.CancelMoveButton.UseVisualStyleBackColor = true;
            // 
            // TeamBarColor
            // 
            this.TeamBarColor.Location = new System.Drawing.Point(770, 9);
            this.TeamBarColor.Name = "TeamBarColor";
            this.TeamBarColor.Size = new System.Drawing.Size(392, 72);
            this.TeamBarColor.TabIndex = 1;
            // 
            // GameFormView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1174, 729);
            this.Controls.Add(this.TeamBarColor);
            this.Controls.Add(this.CancelMoveButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "GameFormView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GameForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button CancelMoveButton;
        private System.Windows.Forms.Label TeamBarColor;
    }
}