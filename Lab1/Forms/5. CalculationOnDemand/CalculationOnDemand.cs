using System;
using System.Windows.Forms;

namespace Lab1.Forms._6._CalculationOnDemand
{
    public partial class CalculationOnDemand : Form
    {
        public CalculationOnDemand()
        {
            InitializeComponent();
        }
        private void btn_Calculation_Click(object sender, EventArgs e)
        {
            try
            {
                int A = int.Parse(tb_First_Number.Text);
                int B = int.Parse(tb_Second_Number.Text);
                string choice = cb_Option.Text;
                string result = "";

                if (choice == "Bảng cửu chương")
                {
                    // Đảm bảo in theo thứ tự tăng dần
                    int start = Math.Min(A, B);
                    int end = Math.Max(A, B);

                    result = $"Bảng cửu chương từ {start} đến {end}:\r\n\r\n";

                    for (int n = start; n <= end; n++)
                    {
                        result += $"--- Bảng cửu chương của {n} ---\r\n";
                        for (int i = 1; i <= 10; i++)
                        {
                            result += $"{n} x {i} = {n * i}\r\n";
                        }
                        result += "\r\n";
                    }
                    tb_Result.Text = result;
                }
                else if (choice == "Tính toán giá trị")
                {
                    int n = A - B;
                    if (n < 0)
                    {
                        result += $"(A - B)! = Không thể tính giai thừa cho số âm ({n})\r\n";
                    }
                    else
                    {
                        long factorial = 1;
                        for (int i = 1; i <= n; i++)
                            factorial *= i;
                        result += $"(A - B)! = {factorial}\r\n";
                    }

                    double sum = 0;
                    for (int i = 1; i <= B; i++)
                        sum += Math.Pow(A, i);

                    result += $"Tổng S = A¹ + A² + ... + Aᴮ = {sum}\r\n";

                    tb_Result.Text = result;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập đúng số nguyên cho A và B!");
            }
        }


        private void btn_Clear_Click(object sender, EventArgs e)
        {
            tb_First_Number.Clear();
            tb_Second_Number.Clear();
            tb_Result.Clear();
            cb_Option.SelectedIndex = -1;
            tb_First_Number.Focus();
        }

        private void btn_Escape_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tb_Result_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
