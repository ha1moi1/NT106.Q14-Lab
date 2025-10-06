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
    public partial class SumTwoNumber : Form
    {
        public SumTwoNumber()
        {
            InitializeComponent();
        }
        private void BaiTap1_Load(object sender, EventArgs e)
        {

        }
        private void firstNumInput_TextChanged(object sender, EventArgs e)
        {

        }
        private void secondNumInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void resultOutput_TextChanged(object sender, EventArgs e)
        {

        }

        private void sumTwoNum_Click(object sender, EventArgs e)
        {
            long firstNum, secondNum;

            // Kiểm tra dữ liệu nhập có phải số không
            bool ok1 = long.TryParse(firstNumInput.Text, out firstNum);
            bool ok2 = long.TryParse(secondNumInput.Text, out secondNum);
            
            if(!ok1 && !ok2)
            {
                MessageBox.Show("Số thứ 1 và Số thứ 2 không phải là số nguyên. Vui lòng nhập lại!");
            }
            else if (!ok1)
            {
                MessageBox.Show("Số thứ 1 không phải là số nguyên. Vui lòng nhập lại!");
            }
            else if (!ok2)
            {
                MessageBox.Show("Số thứ 2 không phải là số nguyên. Vui lòng nhập lại!");
            }
            else
            { 
                long tong = firstNum + secondNum;
                resultOutput.Text = tong.ToString();
            }
            
        }

        private void closeBT1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
