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
    public partial class FindMaxAndMin : Form
    {
        public FindMaxAndMin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tbFirstNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbSecondNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbThirdNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            double firstNum, secondNum, thirdNum;

            bool ok1 = double.TryParse(tbFirstNum.Text, out firstNum); //Kiểm tra số thứ nhất có hợp lệ không?
            bool ok2 = double.TryParse(tbSecondNum.Text, out secondNum);
            bool ok3 = double.TryParse(tbThirdNum.Text, out thirdNum);

            if(!ok1 || !ok2 || !ok3)
            {
                MessageBox.Show("Vui lòng kiểm tra lại số bạn đã nhập!");
                return;
            }

            double MaxNum = Math.Max(firstNum, Math.Max(secondNum, thirdNum));
            double MinNum = Math.Min(firstNum, Math.Min(secondNum, thirdNum));


            tbMaxNum.Text = MaxNum.ToString();
            tbMinNum.Text = MinNum.ToString();
        }

        private void tbMinNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            tbFirstNum.Clear();
            tbSecondNum.Clear();
            tbThirdNum.Clear();
            tbMaxNum.Clear();
            tbMinNum.Clear();
        }
    }
}
