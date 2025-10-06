namespace Lab1.Forms._6._CalculationOnDemand
{
    partial class CalculationOnDemand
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
            this.title = new System.Windows.Forms.Label();
            this.tbFirstNumInput = new System.Windows.Forms.TextBox();
            this.tbSecondNumInput = new System.Windows.Forms.TextBox();
            this.lbFirstNum = new System.Windows.Forms.Label();
            this.lbSecondNum = new System.Windows.Forms.Label();
            this.cbOption = new System.Windows.Forms.ComboBox();
            this.lbOption = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Calibri", 18.32727F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.Location = new System.Drawing.Point(259, 40);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(281, 35);
            this.title.TabIndex = 0;
            this.title.Text = "Tính toán theo yêu cầu";
            // 
            // tbFirstNumInput
            // 
            this.tbFirstNumInput.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFirstNumInput.Location = new System.Drawing.Point(205, 109);
            this.tbFirstNumInput.Name = "tbFirstNumInput";
            this.tbFirstNumInput.Size = new System.Drawing.Size(150, 33);
            this.tbFirstNumInput.TabIndex = 1;
            // 
            // tbSecondNumInput
            // 
            this.tbSecondNumInput.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSecondNumInput.Location = new System.Drawing.Point(597, 109);
            this.tbSecondNumInput.Name = "tbSecondNumInput";
            this.tbSecondNumInput.Size = new System.Drawing.Size(150, 33);
            this.tbSecondNumInput.TabIndex = 2;
            // 
            // lbFirstNum
            // 
            this.lbFirstNum.AutoSize = true;
            this.lbFirstNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFirstNum.Location = new System.Drawing.Point(12, 112);
            this.lbFirstNum.Name = "lbFirstNum";
            this.lbFirstNum.Size = new System.Drawing.Size(197, 26);
            this.lbFirstNum.TabIndex = 3;
            this.lbFirstNum.Text = "Nhập số thứ nhất (A):";
            // 
            // lbSecondNum
            // 
            this.lbSecondNum.AutoSize = true;
            this.lbSecondNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSecondNum.Location = new System.Drawing.Point(418, 112);
            this.lbSecondNum.Name = "lbSecondNum";
            this.lbSecondNum.Size = new System.Drawing.Size(183, 26);
            this.lbSecondNum.TabIndex = 4;
            this.lbSecondNum.Text = "Nhập số thứ hai (B):";
            // 
            // cbOption
            // 
            this.cbOption.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOption.FormattingEnabled = true;
            this.cbOption.Items.AddRange(new object[] {
            "Bảng cửu chương",
            "Tính toán giá trị"});
            this.cbOption.Location = new System.Drawing.Point(205, 179);
            this.cbOption.Name = "cbOption";
            this.cbOption.Size = new System.Drawing.Size(171, 34);
            this.cbOption.TabIndex = 5;
            // 
            // lbOption
            // 
            this.lbOption.AutoSize = true;
            this.lbOption.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOption.Location = new System.Drawing.Point(112, 182);
            this.lbOption.Name = "lbOption";
            this.lbOption.Size = new System.Drawing.Size(97, 26);
            this.lbOption.TabIndex = 6;
            this.lbOption.Text = "Lựa chọn:";
            // 
            // CalculationOnDemand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cbOption);
            this.Controls.Add(this.lbOption);
            this.Controls.Add(this.lbSecondNum);
            this.Controls.Add(this.lbFirstNum);
            this.Controls.Add(this.tbSecondNumInput);
            this.Controls.Add(this.tbFirstNumInput);
            this.Controls.Add(this.title);
            this.Name = "CalculationOnDemand";
            this.Text = "Calculation On Demand";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label title;
        private System.Windows.Forms.TextBox tbFirstNumInput;
        private System.Windows.Forms.TextBox tbSecondNumInput;
        private System.Windows.Forms.Label lbFirstNum;
        private System.Windows.Forms.Label lbSecondNum;
        private System.Windows.Forms.ComboBox cbOption;
        private System.Windows.Forms.Label lbOption;
    }
}