namespace Lab1
{
    partial class SumTwoNumber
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
            this.firstNum = new System.Windows.Forms.Label();
            this.secondNum = new System.Windows.Forms.Label();
            this.secondNumInput = new System.Windows.Forms.TextBox();
            this.firstNumInput = new System.Windows.Forms.TextBox();
            this.title = new System.Windows.Forms.Label();
            this.result = new System.Windows.Forms.Label();
            this.resultOutput = new System.Windows.Forms.TextBox();
            this.sumTwoNum = new System.Windows.Forms.Button();
            this.closeBT1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // firstNum
            // 
            this.firstNum.AutoSize = true;
            this.firstNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.firstNum.Location = new System.Drawing.Point(115, 136);
            this.firstNum.Name = "firstNum";
            this.firstNum.Size = new System.Drawing.Size(181, 26);
            this.firstNum.TabIndex = 2;
            this.firstNum.Text = "Số nguyên thứ nhất";
            // 
            // secondNum
            // 
            this.secondNum.AutoSize = true;
            this.secondNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.secondNum.Location = new System.Drawing.Point(128, 223);
            this.secondNum.Name = "secondNum";
            this.secondNum.Size = new System.Drawing.Size(168, 26);
            this.secondNum.TabIndex = 3;
            this.secondNum.Text = "Số nguyên thứ hai";
            // 
            // secondNumInput
            // 
            this.secondNumInput.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.secondNumInput.Location = new System.Drawing.Point(293, 220);
            this.secondNumInput.Name = "secondNumInput";
            this.secondNumInput.Size = new System.Drawing.Size(405, 29);
            this.secondNumInput.TabIndex = 4;
            this.secondNumInput.TextChanged += new System.EventHandler(this.secondNumInput_TextChanged);
            // 
            // firstNumInput
            // 
            this.firstNumInput.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.firstNumInput.Location = new System.Drawing.Point(293, 136);
            this.firstNumInput.Name = "firstNumInput";
            this.firstNumInput.Size = new System.Drawing.Size(405, 29);
            this.firstNumInput.TabIndex = 5;
            this.firstNumInput.TextChanged += new System.EventHandler(this.firstNumInput_TextChanged);
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Calibri", 15.70909F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.Location = new System.Drawing.Point(275, 37);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(230, 29);
            this.title.TabIndex = 6;
            this.title.Text = "Tính tổng 2 số nguyên";
            // 
            // result
            // 
            this.result.AutoSize = true;
            this.result.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result.Location = new System.Drawing.Point(130, 298);
            this.result.Name = "result";
            this.result.Size = new System.Drawing.Size(166, 26);
            this.result.TabIndex = 7;
            this.result.Text = "Kết quả phép tính";
            // 
            // resultOutput
            // 
            this.resultOutput.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultOutput.Location = new System.Drawing.Point(293, 298);
            this.resultOutput.Name = "resultOutput";
            this.resultOutput.ReadOnly = true;
            this.resultOutput.Size = new System.Drawing.Size(405, 29);
            this.resultOutput.TabIndex = 8;
            this.resultOutput.TextChanged += new System.EventHandler(this.resultOutput_TextChanged);
            // 
            // sumTwoNum
            // 
            this.sumTwoNum.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sumTwoNum.Location = new System.Drawing.Point(328, 368);
            this.sumTwoNum.Name = "sumTwoNum";
            this.sumTwoNum.Size = new System.Drawing.Size(126, 52);
            this.sumTwoNum.TabIndex = 9;
            this.sumTwoNum.Text = "Tính toán";
            this.sumTwoNum.UseVisualStyleBackColor = true;
            this.sumTwoNum.Click += new System.EventHandler(this.sumTwoNum_Click);
            // 
            // closeBT1
            // 
            this.closeBT1.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closeBT1.Location = new System.Drawing.Point(641, 368);
            this.closeBT1.Name = "closeBT1";
            this.closeBT1.Size = new System.Drawing.Size(126, 52);
            this.closeBT1.TabIndex = 10;
            this.closeBT1.Text = "Thoát";
            this.closeBT1.UseVisualStyleBackColor = true;
            this.closeBT1.Click += new System.EventHandler(this.closeBT1_Click);
            // 
            // SumTwoNumber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.closeBT1);
            this.Controls.Add(this.sumTwoNum);
            this.Controls.Add(this.resultOutput);
            this.Controls.Add(this.result);
            this.Controls.Add(this.title);
            this.Controls.Add(this.firstNumInput);
            this.Controls.Add(this.secondNumInput);
            this.Controls.Add(this.secondNum);
            this.Controls.Add(this.firstNum);
            this.Name = "SumTwoNumber";
            this.Text = "Sumary Two Number";
            this.Load += new System.EventHandler(this.BaiTap1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label firstNum;
        private System.Windows.Forms.Label secondNum;
        private System.Windows.Forms.TextBox secondNumInput;
        private System.Windows.Forms.TextBox firstNumInput;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label result;
        private System.Windows.Forms.TextBox resultOutput;
        private System.Windows.Forms.Button sumTwoNum;
        private System.Windows.Forms.Button closeBT1;
    }
}