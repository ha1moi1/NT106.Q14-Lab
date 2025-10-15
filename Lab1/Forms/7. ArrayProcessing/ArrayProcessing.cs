using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1.Forms._7._ArrayProcessing
{
    public partial class ArrayProcessing : Form
    {
        public ArrayProcessing()
        {
            InitializeComponent();
        }

        private void tb_Input_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Print_Click(object sender, EventArgs e)
        {
            string input = tb_Input.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập họ tên và danh sách điểm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] parts = input.Split(',');
            if (parts.Length < 2)
            {
                MessageBox.Show("Định dạng sai! Ví dụ: Nguyễn Thị A, 7.5, 8, 9, 10", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = parts[0].Trim();
            double[] scores = new double[parts.Length - 1];

            for (int i = 1; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i].Trim(), out double score))
                {
                    MessageBox.Show($"Điểm thứ {i} không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                scores[i - 1] = score;
            }

            double avg = scores.Average();
            double max = scores.Max();
            double min = scores.Min();
            int pass = scores.Count(x => x >= 5);
            int fail = scores.Length - pass;

            string rank;
            if (avg >= 8 && scores.All(x => x >= 6.5))
                rank = "Giỏi";
            else if (avg >= 6.5 && scores.All(x => x >= 5))
                rank = "Khá";
            else if (avg >= 5 && scores.All(x => x >= 3.5))
                rank = "Trung bình";
            else if (avg >= 3.5 && scores.Any(x => x < 2))
                rank = "Yếu";
            else
                rank = "Kém";

            string result = $"Họ và tên: {name}\r\n\r\nDanh sách điểm:\r\n";
            for (int i = 0; i < scores.Length; i++)
            {
                result += $"Môn {i + 1}: {scores[i]}\r\n";
            }

            result += $"\r\nĐiểm trung bình: {avg:F2}" +
                      $"\r\nĐiểm cao nhất: {max}" +
                      $"\r\nĐiểm thấp nhất: {min}" +
                      $"\r\nSố môn đậu: {pass}" +
                      $"\r\nSố môn không đậu: {fail}" +
                      $"\r\nXếp loại: {rank}";

            MessageBox.Show(result, "Kết quả xử lý", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===== Nút Xóa =====
        private void btn_Clear_Click(object sender, EventArgs e)
        {
            tb_Input.Clear();
        }

        // ===== Nút Thoát =====
        private void btn_Close_Click(object sender, EventArgs e)
        {
                this.Close();
        }
    }
}
