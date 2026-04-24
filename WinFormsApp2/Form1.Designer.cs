namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxPath = new TextBox();
            buttonStart = new Button();
            buttonCancel = new Button();
            numericShift = new NumericUpDown();
            labelStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)numericShift).BeginInit();
            SuspendLayout();
            // 
            // textBoxPath
            // 
            textBoxPath.Location = new Point(291, 70);
            textBoxPath.Name = "textBoxPath";
            textBoxPath.Size = new Size(225, 23);
            textBoxPath.TabIndex = 0;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(220, 126);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(75, 23);
            buttonStart.TabIndex = 1;
            buttonStart.Text = "Обработать";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click_1;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(505, 126);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 2;
            buttonCancel.Text = "Отмените";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // numericShift
            // 
            numericShift.Location = new Point(353, 171);
            numericShift.Name = "numericShift";
            numericShift.Size = new Size(120, 23);
            numericShift.TabIndex = 3;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(324, 29);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(149, 15);
            labelStatus.TabIndex = 4;
            labelStatus.Text = "Шрифт Плесени с Сыром";
            labelStatus.Click += labelStatus_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelStatus);
            Controls.Add(numericShift);
            Controls.Add(buttonCancel);
            Controls.Add(buttonStart);
            Controls.Add(textBoxPath);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numericShift).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxPath;
        private Button buttonStart;
        private Button buttonCancel;
        private NumericUpDown numericShift;
        private Label labelStatus;
    }
}
