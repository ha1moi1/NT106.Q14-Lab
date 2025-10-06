namespace Lab1
{
    partial class FindMaxAndMin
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
            this.tbFirstNum = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tbSecondNum = new System.Windows.Forms.TextBox();
            this.tbThirdNum = new System.Windows.Forms.TextBox();
            this.lbFirstNum = new System.Windows.Forms.Label();
            this.lbSecondNum = new System.Windows.Forms.Label();
            this.lbThirdNum = new System.Windows.Forms.Label();
            this.title = new System.Windows.Forms.Label();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lbMaxNum = new System.Windows.Forms.Label();
            this.tbMaxNum = new System.Windows.Forms.TextBox();
            this.lbMinNum = new System.Windows.Forms.Label();
            this.tbMinNum = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // tbFirstNum
            // 
            this.tbFirstNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFirstNum.Location = new System.Drawing.Point(131, 126);
            this.tbFirstNum.Name = "tbFirstNum";
            this.tbFirstNum.Size = new System.Drawing.Size(110, 33);
            this.tbFirstNum.TabIndex = 0;
            this.tbFirstNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbFirstNum.TextChanged += new System.EventHandler(this.tbFirstNum_TextChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(18, 18);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // tbSecondNum
            // 
            this.tbSecondNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSecondNum.Location = new System.Drawing.Point(406, 130);
            this.tbSecondNum.Name = "tbSecondNum";
            this.tbSecondNum.Size = new System.Drawing.Size(110, 33);
            this.tbSecondNum.TabIndex = 2;
            this.tbSecondNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbSecondNum.TextChanged += new System.EventHandler(this.tbSecondNum_TextChanged);
            // 
            // tbThirdNum
            // 
            this.tbThirdNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbThirdNum.Location = new System.Drawing.Point(678, 131);
            this.tbThirdNum.Name = "tbThirdNum";
            this.tbThirdNum.Size = new System.Drawing.Size(110, 33);
            this.tbThirdNum.TabIndex = 3;
            this.tbThirdNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbThirdNum.TextChanged += new System.EventHandler(this.tbThirdNum_TextChanged);
            // 
            // lbFirstNum
            // 
            this.lbFirstNum.AutoSize = true;
            this.lbFirstNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFirstNum.Location = new System.Drawing.Point(12, 130);
            this.lbFirstNum.Name = "lbFirstNum";
            this.lbFirstNum.Size = new System.Drawing.Size(113, 26);
            this.lbFirstNum.TabIndex = 4;
            this.lbFirstNum.Text = "Số thứ nhất";
            // 
            // lbSecondNum
            // 
            this.lbSecondNum.AutoSize = true;
            this.lbSecondNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSecondNum.ForeColor = System.Drawing.Color.Black;
            this.lbSecondNum.Location = new System.Drawing.Point(300, 133);
            this.lbSecondNum.Name = "lbSecondNum";
            this.lbSecondNum.Size = new System.Drawing.Size(100, 26);
            this.lbSecondNum.TabIndex = 5;
            this.lbSecondNum.Text = "Số thứ hai";
            // 
            // lbThirdNum
            // 
            this.lbThirdNum.AutoSize = true;
            this.lbThirdNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbThirdNum.ForeColor = System.Drawing.Color.Black;
            this.lbThirdNum.Location = new System.Drawing.Point(577, 131);
            this.lbThirdNum.Name = "lbThirdNum";
            this.lbThirdNum.Size = new System.Drawing.Size(95, 26);
            this.lbThirdNum.TabIndex = 6;
            this.lbThirdNum.Text = "Số thứ ba";
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Calibri", 20.29091F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.ForeColor = System.Drawing.Color.Black;
            this.title.Location = new System.Drawing.Point(190, 33);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(408, 39);
            this.title.TabIndex = 7;
            this.title.Text = "Tìm số lớn nhất và số bé nhất";
            // 
            // btnFind
            // 
            this.btnFind.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.Location = new System.Drawing.Point(95, 242);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(110, 43);
            this.btnFind.TabIndex = 8;
            this.btnFind.Text = "Tìm";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(342, 242);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 43);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(582, 242);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 43);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Thoát";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lbMaxNum
            // 
            this.lbMaxNum.AutoSize = true;
            this.lbMaxNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxNum.Location = new System.Drawing.Point(96, 368);
            this.lbMaxNum.Name = "lbMaxNum";
            this.lbMaxNum.Size = new System.Drawing.Size(110, 26);
            this.lbMaxNum.TabIndex = 12;
            this.lbMaxNum.Text = "Số lớn nhất";
            // 
            // tbMaxNum
            // 
            this.tbMaxNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMaxNum.Location = new System.Drawing.Point(212, 365);
            this.tbMaxNum.Name = "tbMaxNum";
            this.tbMaxNum.ReadOnly = true;
            this.tbMaxNum.Size = new System.Drawing.Size(110, 33);
            this.tbMaxNum.TabIndex = 11;
            this.tbMaxNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbMinNum
            // 
            this.lbMinNum.AutoSize = true;
            this.lbMinNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinNum.Location = new System.Drawing.Point(434, 368);
            this.lbMinNum.Name = "lbMinNum";
            this.lbMinNum.Size = new System.Drawing.Size(115, 26);
            this.lbMinNum.TabIndex = 14;
            this.lbMinNum.Text = "Số nhỏ nhất";
            // 
            // tbMinNum
            // 
            this.tbMinNum.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMinNum.Location = new System.Drawing.Point(555, 365);
            this.tbMinNum.Name = "tbMinNum";
            this.tbMinNum.ReadOnly = true;
            this.tbMinNum.Size = new System.Drawing.Size(110, 33);
            this.tbMinNum.TabIndex = 13;
            this.tbMinNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbMinNum.TextChanged += new System.EventHandler(this.tbMinNum_TextChanged);
            // 
            // FindMaxAndMin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbMinNum);
            this.Controls.Add(this.tbMinNum);
            this.Controls.Add(this.lbMaxNum);
            this.Controls.Add(this.tbMaxNum);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.title);
            this.Controls.Add(this.lbThirdNum);
            this.Controls.Add(this.lbSecondNum);
            this.Controls.Add(this.lbFirstNum);
            this.Controls.Add(this.tbThirdNum);
            this.Controls.Add(this.tbSecondNum);
            this.Controls.Add(this.tbFirstNum);
            this.Name = "FindMaxAndMin";
            this.Text = "Find Max Number and Min Number";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbFirstNum;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox tbSecondNum;
        private System.Windows.Forms.TextBox tbThirdNum;
        private System.Windows.Forms.Label lbFirstNum;
        private System.Windows.Forms.Label lbSecondNum;
        private System.Windows.Forms.Label lbThirdNum;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lbMaxNum;
        private System.Windows.Forms.TextBox tbMaxNum;
        private System.Windows.Forms.Label lbMinNum;
        private System.Windows.Forms.TextBox tbMinNum;
    }
}