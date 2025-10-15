using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1
{
    public partial class ReadNum : Form
    {
        public ReadNum()
        {
            InitializeComponent();
        }

        private void btnReadNum_Click(object sender, EventArgs e)
        {
            int number;
            if (!int.TryParse(tbReadNum.Text, out number))
            {
                MessageBox.Show("Số vừa nhập không hợp lệ, vui lòng kiểm tra lại!");
                tbReadNum.Clear();
                tbReadNum.Focus();
                return;
            }


            switch (number)
            {
                case 0:
                    {
                        tbResult.Text = "Không";
                        break;
                    }
                case 1:
                    {
                        tbResult.Text = "Một";
                        break;
                    }
                case 2:
                    {
                        tbResult.Text = "Hai";
                        break;
                    }
                case 3:
                    {
                        tbResult.Text = "Ba";
                        break;
                    }
                case 4:
                    {
                        tbResult.Text = "Bốn";
                        break;
                    }
                case 5:
                    {
                        tbResult.Text = "Năm";
                        break;
                    }
                case 6:
                    {
                        tbResult.Text = "Sáu";
                        break;
                    }
                case 7:
                    {
                        tbResult.Text = "Bảy";
                        break;
                    }
                case 8:
                    {
                        tbResult.Text = "Tám";
                        break;
                    }
                case 9:
                    {
                        tbResult.Text = "Hai";
                        break;
                    }
                default:
                    {
                        MessageBox.Show("Số vừa nhập không hợp lệ, vui lòng kiểm tra lại!");
                        return;
                    }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbReadNum.Clear();
            tbResult.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
