using System;
using System.Windows.Forms;

namespace Lab1.Forms._6._Zodiac
{
    public partial class Zodiac : Form
    {
        public Zodiac()
        {
            InitializeComponent();
        }

        private void btn_Find_Zodiac_Click(object sender, EventArgs e)
        {
            // Lấy ngày tháng năm từ DateTimePicker
            DateTime birthDate = dtp_Birthday.Value;
            int day = birthDate.Day;
            int month = birthDate.Month;

            string zodiac = "";

            // Xác định cung hoàng đạo
            switch (month)
            {
                case 1:
                    zodiac = (day >= 21) ? "Bảo Bình" : "Ma Kết";
                    break;
                case 2:
                    zodiac = (day >= 20) ? "Song Ngư" : "Bảo Bình";
                    break;
                case 3:
                    zodiac = (day >= 21) ? "Bạch Dương" : "Song Ngư";
                    break;
                case 4:
                    zodiac = (day >= 21) ? "Kim Ngưu" : "Bạch Dương";
                    break;
                case 5:
                    zodiac = (day >= 22) ? "Song Tử" : "Kim Ngưu";
                    break;
                case 6:
                    zodiac = (day >= 22) ? "Cự Giải" : "Song Tử";
                    break;
                case 7:
                    zodiac = (day >= 23) ? "Sư Tử" : "Cự Giải";
                    break;
                case 8:
                    zodiac = (day >= 23) ? "Xử Nữ" : "Sư Tử";
                    break;
                case 9:
                    zodiac = (day >= 24) ? "Thiên Bình" : "Xử Nữ";
                    break;
                case 10:
                    zodiac = (day >= 24) ? "Bọ Cạp" : "Thiên Bình";
                    break;
                case 11:
                    zodiac = (day >= 23) ? "Nhân Mã" : "Bọ Cạp";
                    break;
                case 12:
                    zodiac = (day >= 22) ? "Ma Kết" : "Nhân Mã";
                    break;
            }

            MessageBox.Show($"Cung hoàng đạo của bạn là: {zodiac}", "Kết quả");
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            dtp_Birthday.Value = DateTime.Now;
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
