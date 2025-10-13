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
            this.tb_First_Number = new System.Windows.Forms.TextBox();
            this.tb_Second_Number = new System.Windows.Forms.TextBox();
            this.lbFirstNum = new System.Windows.Forms.Label();
            this.lbSecondNum = new System.Windows.Forms.Label();
            this.cb_Option = new System.Windows.Forms.ComboBox();
            this.lbOption = new System.Windows.Forms.Label();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.btn_Escape = new System.Windows.Forms.Button();
            this.btn_Calculation = new System.Windows.Forms.Button();
            this.tb_Result = new System.Windows.Forms.TextBox();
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
            // tb_First_Number
            // 
            this.tb_First_Number.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_First_Number.Location = new System.Drawing.Point(205, 109);
            this.tb_First_Number.Name = "tb_First_Number";
            this.tb_First_Number.Size = new System.Drawing.Size(150, 33);
            this.tb_First_Number.TabIndex = 1;
            // 
            // tb_Second_Number
            // 
            this.tb_Second_Number.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Second_Number.Location = new System.Drawing.Point(597, 109);
            this.tb_Second_Number.Name = "tb_Second_Number";
            this.tb_Second_Number.Size = new System.Drawing.Size(150, 33);
            this.tb_Second_Number.TabIndex = 2;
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
            // cb_Option
            // 
            this.cb_Option.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_Option.FormattingEnabled = true;
            this.cb_Option.Items.AddRange(new object[] {
            "Bảng cửu chương",
            "Tính toán giá trị"});
            this.cb_Option.Location = new System.Drawing.Point(205, 179);
            this.cb_Option.Name = "cb_Option";
            this.cb_Option.Size = new System.Drawing.Size(150, 30);
            this.cb_Option.TabIndex = 5;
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
            // btn_Clear
            // 
            this.btn_Clear.Font = new System.Drawing.Font("Calibri", 11.12727F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Clear.Location = new System.Drawing.Point(327, 249);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(124, 34);
            this.btn_Clear.TabIndex = 8;
            this.btn_Clear.Text = "Xóa";
            this.btn_Clear.UseVisualStyleBackColor = true;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // btn_Escape
            // 
            this.btn_Escape.Font = new System.Drawing.Font("Calibri", 11.12727F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Escape.Location = new System.Drawing.Point(558, 249);
            this.btn_Escape.Name = "btn_Escape";
            this.btn_Escape.Size = new System.Drawing.Size(124, 34);
            this.btn_Escape.TabIndex = 9;
            this.btn_Escape.Text = "Thoát";
            this.btn_Escape.UseVisualStyleBackColor = true;
            this.btn_Escape.Click += new System.EventHandler(this.btn_Escape_Click);
            // 
            // btn_Calculation
            // 
            this.btn_Calculation.Font = new System.Drawing.Font("Calibri", 11.12727F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Calculation.Location = new System.Drawing.Point(85, 249);
            this.btn_Calculation.Name = "btn_Calculation";
            this.btn_Calculation.Size = new System.Drawing.Size(124, 34);
            this.btn_Calculation.TabIndex = 10;
            this.btn_Calculation.Text = "Tính Toán";
            this.btn_Calculation.UseVisualStyleBackColor = true;
            this.btn_Calculation.Click += new System.EventHandler(this.btn_Calculation_Click);
            // 
            // tb_Result
            // 
            this.tb_Result.Font = new System.Drawing.Font("Calibri", 11.12727F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Result.Location = new System.Drawing.Point(12, 307);
            this.tb_Result.Multiline = true;
            this.tb_Result.Name = "tb_Result";
            this.tb_Result.ReadOnly = true;
            this.tb_Result.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tb_Result.Size = new System.Drawing.Size(776, 185);
            this.tb_Result.TabIndex = 11;
            this.tb_Result.Text = "\r\n";
            this.tb_Result.TextChanged += new System.EventHandler(this.tb_Result_TextChanged);
            // 
            // CalculationOnDemand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 504);
            this.Controls.Add(this.tb_Result);
            this.Controls.Add(this.btn_Calculation);
            this.Controls.Add(this.btn_Escape);
            this.Controls.Add(this.btn_Clear);
            this.Controls.Add(this.cb_Option);
            this.Controls.Add(this.lbOption);
            this.Controls.Add(this.lbSecondNum);
            this.Controls.Add(this.lbFirstNum);
            this.Controls.Add(this.tb_Second_Number);
            this.Controls.Add(this.tb_First_Number);
            this.Controls.Add(this.title);
            this.Name = "CalculationOnDemand";
            this.Text = "Calculation On Demand";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label title;
        private System.Windows.Forms.TextBox tb_First_Number;
        private System.Windows.Forms.TextBox tb_Second_Number;
        private System.Windows.Forms.Label lbFirstNum;
        private System.Windows.Forms.Label lbSecondNum;
        private System.Windows.Forms.ComboBox cb_Option;
        private System.Windows.Forms.Label lbOption;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.Button btn_Escape;
        private System.Windows.Forms.Button btn_Calculation;
        private System.Windows.Forms.TextBox tb_Result;
    }
}