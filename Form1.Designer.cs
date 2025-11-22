namespace RPM_LABA_17
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.maskedTextBoxLength = new System.Windows.Forms.MaskedTextBox();
            this.listBoxArrayInput = new System.Windows.Forms.ListBox();
            this.listBoxArrayOutput = new System.Windows.Forms.ListBox();
            this.buttonInputArray = new System.Windows.Forms.Button();
            this.buttonOutputArray = new System.Windows.Forms.Button();
            this.buttonProcessing = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(336, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ввод размерности массива";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(64, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Обработка массива";
            // 
            // maskedTextBoxLength
            // 
            this.maskedTextBoxLength.Location = new System.Drawing.Point(317, 56);
            this.maskedTextBoxLength.Name = "maskedTextBoxLength";
            this.maskedTextBoxLength.Size = new System.Drawing.Size(230, 20);
            this.maskedTextBoxLength.TabIndex = 2;
            // 
            // listBoxArrayInput
            // 
            this.listBoxArrayInput.FormattingEnabled = true;
            this.listBoxArrayInput.Location = new System.Drawing.Point(317, 92);
            this.listBoxArrayInput.Name = "listBoxArrayInput";
            this.listBoxArrayInput.Size = new System.Drawing.Size(230, 290);
            this.listBoxArrayInput.TabIndex = 3;
            // 
            // listBoxArrayOutput
            // 
            this.listBoxArrayOutput.FormattingEnabled = true;
            this.listBoxArrayOutput.Location = new System.Drawing.Point(20, 53);
            this.listBoxArrayOutput.Name = "listBoxArrayOutput";
            this.listBoxArrayOutput.Size = new System.Drawing.Size(230, 329);
            this.listBoxArrayOutput.TabIndex = 4;
            // 
            // buttonInputArray
            // 
            this.buttonInputArray.Location = new System.Drawing.Point(317, 395);
            this.buttonInputArray.Name = "buttonInputArray";
            this.buttonInputArray.Size = new System.Drawing.Size(230, 37);
            this.buttonInputArray.TabIndex = 5;
            this.buttonInputArray.Text = "Заполнить массив";
            this.buttonInputArray.UseVisualStyleBackColor = true;
            this.buttonInputArray.Click += new System.EventHandler(this.buttonInputArray_Click);
            // 
            // buttonOutputArray
            // 
            this.buttonOutputArray.Location = new System.Drawing.Point(141, 395);
            this.buttonOutputArray.Name = "buttonOutputArray";
            this.buttonOutputArray.Size = new System.Drawing.Size(109, 37);
            this.buttonOutputArray.TabIndex = 6;
            this.buttonOutputArray.Text = "Вывод";
            this.buttonOutputArray.UseVisualStyleBackColor = true;
            this.buttonOutputArray.Click += new System.EventHandler(this.buttonOutputArray_Click);
            // 
            // buttonProcessing
            // 
            this.buttonProcessing.Location = new System.Drawing.Point(20, 395);
            this.buttonProcessing.Name = "buttonProcessing";
            this.buttonProcessing.Size = new System.Drawing.Size(115, 37);
            this.buttonProcessing.TabIndex = 7;
            this.buttonProcessing.Text = "Обработка";
            this.buttonProcessing.UseVisualStyleBackColor = true;
            this.buttonProcessing.Click += new System.EventHandler(this.buttonProcessing_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(559, 450);
            this.Controls.Add(this.buttonProcessing);
            this.Controls.Add(this.buttonOutputArray);
            this.Controls.Add(this.buttonInputArray);
            this.Controls.Add(this.listBoxArrayOutput);
            this.Controls.Add(this.listBoxArrayInput);
            this.Controls.Add(this.maskedTextBoxLength);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxLength;
        private System.Windows.Forms.ListBox listBoxArrayInput;
        private System.Windows.Forms.ListBox listBoxArrayOutput;
        private System.Windows.Forms.Button buttonInputArray;
        private System.Windows.Forms.Button buttonOutputArray;
        private System.Windows.Forms.Button buttonProcessing;
    }
}

