namespace Lab1.Forms
{
    partial class Eating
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
            this.lb_Title = new System.Windows.Forms.Label();
            this.lb_Food_Input = new System.Windows.Forms.Label();
            this.tb_Food_Input = new System.Windows.Forms.TextBox();
            this.tb_List_Food = new System.Windows.Forms.TextBox();
            this.btn_Add = new System.Windows.Forms.Button();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.btn_Close = new System.Windows.Forms.Button();
            this.btn_Find_Food = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lb_Title
            // 
            this.lb_Title.AutoSize = true;
            this.lb_Title.Font = new System.Drawing.Font("Calibri", 15.70909F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Title.Location = new System.Drawing.Point(298, 9);
            this.lb_Title.Name = "lb_Title";
            this.lb_Title.Size = new System.Drawing.Size(165, 29);
            this.lb_Title.TabIndex = 0;
            this.lb_Title.Text = "Hôm nay ăn gì?";
            // 
            // lb_Food_Input
            // 
            this.lb_Food_Input.AutoSize = true;
            this.lb_Food_Input.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Food_Input.Location = new System.Drawing.Point(38, 59);
            this.lb_Food_Input.Name = "lb_Food_Input";
            this.lb_Food_Input.Size = new System.Drawing.Size(118, 23);
            this.lb_Food_Input.TabIndex = 1;
            this.lb_Food_Input.Text = "Nhập món ăn:";
            // 
            // tb_Food_Input
            // 
            this.tb_Food_Input.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Food_Input.Location = new System.Drawing.Point(157, 56);
            this.tb_Food_Input.Name = "tb_Food_Input";
            this.tb_Food_Input.Size = new System.Drawing.Size(252, 29);
            this.tb_Food_Input.TabIndex = 2;
            // 
            // tb_List_Food
            // 
            this.tb_List_Food.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_List_Food.Location = new System.Drawing.Point(415, 56);
            this.tb_List_Food.Multiline = true;
            this.tb_List_Food.Name = "tb_List_Food";
            this.tb_List_Food.ReadOnly = true;
            this.tb_List_Food.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tb_List_Food.Size = new System.Drawing.Size(373, 203);
            this.tb_List_Food.TabIndex = 3;
            // 
            // btn_Add
            // 
            this.btn_Add.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.Location = new System.Drawing.Point(295, 91);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(114, 44);
            this.btn_Add.TabIndex = 4;
            this.btn_Add.Text = "Thêm";
            this.btn_Add.UseVisualStyleBackColor = true;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // btn_Clear
            // 
            this.btn_Clear.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Clear.Location = new System.Drawing.Point(398, 278);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(114, 44);
            this.btn_Clear.TabIndex = 5;
            this.btn_Clear.Text = "Xóa";
            this.btn_Clear.UseVisualStyleBackColor = true;
            // 
            // btn_Close
            // 
            this.btn_Close.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Close.Location = new System.Drawing.Point(600, 278);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(114, 44);
            this.btn_Close.TabIndex = 6;
            this.btn_Close.Text = "Thoát";
            this.btn_Close.UseVisualStyleBackColor = true;
            // 
            // btn_Find_Food
            // 
            this.btn_Find_Food.Font = new System.Drawing.Font("Calibri", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Find_Food.Location = new System.Drawing.Point(114, 278);
            this.btn_Find_Food.Name = "btn_Find_Food";
            this.btn_Find_Food.Size = new System.Drawing.Size(166, 44);
            this.btn_Find_Food.TabIndex = 7;
            this.btn_Find_Food.Text = "Tìm món ăn";
            this.btn_Find_Food.UseVisualStyleBackColor = true;
            this.btn_Find_Food.Click += new System.EventHandler(this.btn_Find_Food_Click);
            // 
            // Eating
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_Find_Food);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.btn_Clear);
            this.Controls.Add(this.btn_Add);
            this.Controls.Add(this.tb_List_Food);
            this.Controls.Add(this.tb_Food_Input);
            this.Controls.Add(this.lb_Food_Input);
            this.Controls.Add(this.lb_Title);
            this.Name = "Eating";
            this.Text = "Eating";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_Title;
        private System.Windows.Forms.Label lb_Food_Input;
        private System.Windows.Forms.TextBox tb_Food_Input;
        private System.Windows.Forms.TextBox tb_List_Food;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_Find_Food;
    }
}