namespace PracticalTaskThird
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxX = new System.Windows.Forms.TextBox();
            this.textBoxY = new System.Windows.Forms.TextBox();
            this.textBoxOutput = new System.Windows.Forms.TextBox();
            this.buttonStart = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.radioButtonSin = new System.Windows.Forms.RadioButton();
            this.radioButtonCos = new System.Windows.Forms.RadioButton();
            this.radioButtonTan = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "X=";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Y=";
            // 
            // textBoxX
            // 
            this.textBoxX.Location = new System.Drawing.Point(39, 25);
            this.textBoxX.Name = "textBoxX";
            this.textBoxX.Size = new System.Drawing.Size(100, 20);
            this.textBoxX.TabIndex = 3;
            // 
            // textBoxY
            // 
            this.textBoxY.Location = new System.Drawing.Point(39, 67);
            this.textBoxY.Name = "textBoxY";
            this.textBoxY.Size = new System.Drawing.Size(100, 20);
            this.textBoxY.TabIndex = 4;
            // 
            // textBoxOutput
            // 
            this.textBoxOutput.Location = new System.Drawing.Point(15, 119);
            this.textBoxOutput.Multiline = true;
            this.textBoxOutput.Name = "textBoxOutput";
            this.textBoxOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxOutput.Size = new System.Drawing.Size(252, 157);
            this.textBoxOutput.TabIndex = 6;
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(192, 308);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(75, 23);
            this.buttonStart.TabIndex = 7;
            this.buttonStart.Text = "Пуск";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(16, 308);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(75, 23);
            this.buttonClear.TabIndex = 8;
            this.buttonClear.Text = "Очистить";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // radioButtonSin
            // 
            this.radioButtonSin.AutoSize = true;
            this.radioButtonSin.Location = new System.Drawing.Point(192, 22);
            this.radioButtonSin.Name = "radioButtonSin";
            this.radioButtonSin.Size = new System.Drawing.Size(40, 17);
            this.radioButtonSin.TabIndex = 9;
            this.radioButtonSin.TabStop = true;
            this.radioButtonSin.Text = "Sin";
            this.radioButtonSin.UseVisualStyleBackColor = true;
            // 
            // radioButtonCos
            // 
            this.radioButtonCos.AutoSize = true;
            this.radioButtonCos.Location = new System.Drawing.Point(192, 49);
            this.radioButtonCos.Name = "radioButtonCos";
            this.radioButtonCos.Size = new System.Drawing.Size(43, 17);
            this.radioButtonCos.TabIndex = 10;
            this.radioButtonCos.TabStop = true;
            this.radioButtonCos.Text = "Cos";
            this.radioButtonCos.UseVisualStyleBackColor = true;
            // 
            // radioButtonTan
            // 
            this.radioButtonTan.AutoSize = true;
            this.radioButtonTan.Location = new System.Drawing.Point(192, 75);
            this.radioButtonTan.Name = "radioButtonTan";
            this.radioButtonTan.Size = new System.Drawing.Size(44, 17);
            this.radioButtonTan.TabIndex = 11;
            this.radioButtonTan.TabStop = true;
            this.radioButtonTan.Text = "Tan";
            this.radioButtonTan.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(288, 356);
            this.Controls.Add(this.radioButtonTan);
            this.Controls.Add(this.radioButtonCos);
            this.Controls.Add(this.radioButtonSin);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.textBoxOutput);
            this.Controls.Add(this.textBoxY);
            this.Controls.Add(this.textBoxX);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Практическое задание 3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxX;
        private System.Windows.Forms.TextBox textBoxY;
        private System.Windows.Forms.TextBox textBoxOutput;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.RadioButton radioButtonSin;
        private System.Windows.Forms.RadioButton radioButtonCos;
        private System.Windows.Forms.RadioButton radioButtonTan;
    }
}

