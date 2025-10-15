using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1.Forms._3._1_ReadNum_version_Pro
{
    public partial class ReadNumPro : Form
    {
        public ReadNumPro()
        {
            InitializeComponent();
        }

        private void title_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbReadNum.Clear();
            tbResult.Clear();
        }

        private void btnReadNum_Click(object sender, EventArgs e)
        {
            string input = tbReadNum.Text.Trim();

            // Kiểm tra xem có phải là số hợp lệ không
            if (!ulong.TryParse(input, out ulong number))
            {
                MessageBox.Show("Số vừa nhập không hợp lệ, vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra độ dài (tối đa 12 chữ số)
            if (input.Length > 12)
            {
                MessageBox.Show("Số chỉ được phép tối đa 12 chữ số!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tbResult.Text = ReadNumber(number);
        }


        private void tbResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbResult_Click(object sender, EventArgs e)
        {

        }

        private void tbReadNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbNum_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private string ReadNumber(ulong number)
        {
            if (number == 0) return "Không";

            string[] units = { "", "ngàn", "triệu", "tỷ" };
            string result = "";
            int unitIndex = 0;

            while (number > 0)
            {
                int group = (int)(number % 1000);
                if (group != 0)
                {
                    string groupText = ReadThreeDigits(group);
                    if (unitIndex > 0)
                        result = $"{groupText} {units[unitIndex]} {result}".Trim();
                    else
                        result = $"{groupText} {result}".Trim();
                }
                number /= 1000;
                unitIndex++;
            }

            return CapitalizeFirst(result.Trim());
        }

        private string ReadThreeDigits(int num)
        {
            string[] ones = { "", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

            int hundreds = num / 100;
            int tens = (num % 100) / 10;
            int onesDigit = num % 10;

            string result = "";

            if (hundreds > 0)
            {
                result += ones[hundreds] + " trăm";
                if (tens == 0 && onesDigit != 0)
                    result += " lẻ";
            }

            if (tens > 0)
            {
                if (tens == 1)
                    result += " mười";
                else
                    result += " " + ones[tens] + " mươi";
            }

            if (onesDigit > 0)
            {
                if (tens > 1 && onesDigit == 1)
                    result += " mốt";
                else if (onesDigit == 5 && tens > 0)
                    result += " lăm";
                else
                    result += " " + ones[onesDigit];
            }

            return result.Trim();
        }

        private string CapitalizeFirst(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return char.ToUpper(s[0]) + s.Substring(1);
        }

    }
}
