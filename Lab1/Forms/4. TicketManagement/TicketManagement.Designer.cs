namespace Lab1
{
    partial class TicketManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TicketManagement));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnRoom3 = new System.Windows.Forms.Button();
            this.btnRoom2 = new System.Windows.Forms.Button();
            this.btnRoom1 = new System.Windows.Forms.Button();
            this.btnChooseSeat = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pbDaoPhoVaPiano = new System.Windows.Forms.PictureBox();
            this.pbMai = new System.Windows.Forms.PictureBox();
            this.pbMuaDo = new System.Windows.Forms.PictureBox();
            this.pbGapLaiChiBau = new System.Windows.Forms.PictureBox();
            this.pbAvengerEndGame = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDaoPhoVaPiano)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMuaDo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGapLaiChiBau)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvengerEndGame)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnRoom3);
            this.panel1.Controls.Add(this.btnRoom2);
            this.panel1.Controls.Add(this.btnRoom1);
            this.panel1.Controls.Add(this.btnChooseSeat);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(1107, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(155, 676);
            this.panel1.TabIndex = 0;
            // 
            // btnRoom3
            // 
            this.btnRoom3.Location = new System.Drawing.Point(3, 299);
            this.btnRoom3.Name = "btnRoom3";
            this.btnRoom3.Size = new System.Drawing.Size(149, 23);
            this.btnRoom3.TabIndex = 4;
            this.btnRoom3.Text = "Phòng chiếu số 3";
            this.btnRoom3.UseVisualStyleBackColor = true;
            this.btnRoom3.Click += new System.EventHandler(this.btnRoom3_Click);
            // 
            // btnRoom2
            // 
            this.btnRoom2.Location = new System.Drawing.Point(3, 270);
            this.btnRoom2.Name = "btnRoom2";
            this.btnRoom2.Size = new System.Drawing.Size(149, 23);
            this.btnRoom2.TabIndex = 3;
            this.btnRoom2.Text = "Phòng chiếu số 2";
            this.btnRoom2.UseVisualStyleBackColor = true;
            this.btnRoom2.Click += new System.EventHandler(this.btnRoom2_Click);
            // 
            // btnRoom1
            // 
            this.btnRoom1.Location = new System.Drawing.Point(3, 241);
            this.btnRoom1.Name = "btnRoom1";
            this.btnRoom1.Size = new System.Drawing.Size(149, 23);
            this.btnRoom1.TabIndex = 2;
            this.btnRoom1.Text = "Phòng chiếu số 1";
            this.btnRoom1.UseVisualStyleBackColor = true;
            this.btnRoom1.Click += new System.EventHandler(this.btnRoom1_Click);
            // 
            // btnChooseSeat
            // 
            this.btnChooseSeat.Enabled = false;
            this.btnChooseSeat.Font = new System.Drawing.Font("Calibri", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChooseSeat.Location = new System.Drawing.Point(6, 584);
            this.btnChooseSeat.Name = "btnChooseSeat";
            this.btnChooseSeat.Size = new System.Drawing.Size(146, 89);
            this.btnChooseSeat.TabIndex = 1;
            this.btnChooseSeat.Text = "Chọn Ghế";
            this.btnChooseSeat.UseVisualStyleBackColor = true;
            this.btnChooseSeat.Click += new System.EventHandler(this.btnChooseSeat_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Controls.Add(this.pbDaoPhoVaPiano);
            this.flowLayoutPanel1.Controls.Add(this.pbMai);
            this.flowLayoutPanel1.Controls.Add(this.pbMuaDo);
            this.flowLayoutPanel1.Controls.Add(this.pbGapLaiChiBau);
            this.flowLayoutPanel1.Controls.Add(this.pbAvengerEndGame);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1107, 676);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // pbDaoPhoVaPiano
            // 
            this.pbDaoPhoVaPiano.Image = ((System.Drawing.Image)(resources.GetObject("pbDaoPhoVaPiano.Image")));
            this.pbDaoPhoVaPiano.Location = new System.Drawing.Point(3, 3);
            this.pbDaoPhoVaPiano.Name = "pbDaoPhoVaPiano";
            this.pbDaoPhoVaPiano.Size = new System.Drawing.Size(368, 494);
            this.pbDaoPhoVaPiano.TabIndex = 1;
            this.pbDaoPhoVaPiano.TabStop = false;
            this.pbDaoPhoVaPiano.Click += new System.EventHandler(this.pbDaoPhoVaPiano_Click);
            // 
            // pbMai
            // 
            this.pbMai.Image = ((System.Drawing.Image)(resources.GetObject("pbMai.Image")));
            this.pbMai.Location = new System.Drawing.Point(377, 3);
            this.pbMai.Name = "pbMai";
            this.pbMai.Size = new System.Drawing.Size(349, 494);
            this.pbMai.TabIndex = 2;
            this.pbMai.TabStop = false;
            this.pbMai.Click += new System.EventHandler(this.pbMai_Click);
            // 
            // pbMuaDo
            // 
            this.pbMuaDo.Image = ((System.Drawing.Image)(resources.GetObject("pbMuaDo.Image")));
            this.pbMuaDo.Location = new System.Drawing.Point(732, 3);
            this.pbMuaDo.Name = "pbMuaDo";
            this.pbMuaDo.Size = new System.Drawing.Size(349, 494);
            this.pbMuaDo.TabIndex = 3;
            this.pbMuaDo.TabStop = false;
            this.pbMuaDo.Click += new System.EventHandler(this.pbMuaDo_Click);
            // 
            // pbGapLaiChiBau
            // 
            this.pbGapLaiChiBau.Image = ((System.Drawing.Image)(resources.GetObject("pbGapLaiChiBau.Image")));
            this.pbGapLaiChiBau.Location = new System.Drawing.Point(3, 503);
            this.pbGapLaiChiBau.Name = "pbGapLaiChiBau";
            this.pbGapLaiChiBau.Size = new System.Drawing.Size(368, 494);
            this.pbGapLaiChiBau.TabIndex = 4;
            this.pbGapLaiChiBau.TabStop = false;
            this.pbGapLaiChiBau.Click += new System.EventHandler(this.pbGapLaiChiBau_Click);
            // 
            // pbAvengerEndGame
            // 
            this.pbAvengerEndGame.Image = ((System.Drawing.Image)(resources.GetObject("pbAvengerEndGame.Image")));
            this.pbAvengerEndGame.Location = new System.Drawing.Point(377, 503);
            this.pbAvengerEndGame.Name = "pbAvengerEndGame";
            this.pbAvengerEndGame.Size = new System.Drawing.Size(349, 494);
            this.pbAvengerEndGame.TabIndex = 5;
            this.pbAvengerEndGame.TabStop = false;
            this.pbAvengerEndGame.Click += new System.EventHandler(this.pbAvengerEndGame_Click);
            // 
            // TicketManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 676);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Name = "TicketManagement";
            this.Text = "Đặt vé xem phim";
            this.panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbDaoPhoVaPiano)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMuaDo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGapLaiChiBau)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvengerEndGame)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnChooseSeat;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.PictureBox pbDaoPhoVaPiano;
        private System.Windows.Forms.PictureBox pbMai;
        private System.Windows.Forms.PictureBox pbMuaDo;
        private System.Windows.Forms.PictureBox pbGapLaiChiBau;
        private System.Windows.Forms.PictureBox pbAvengerEndGame;
        private System.Windows.Forms.Button btnRoom3;
        private System.Windows.Forms.Button btnRoom2;
        private System.Windows.Forms.Button btnRoom1;
    }
}