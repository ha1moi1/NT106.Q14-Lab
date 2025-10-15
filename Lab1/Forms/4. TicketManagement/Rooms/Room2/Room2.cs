using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab1.Forms._4._TicketManagement
{
    public partial class Room2 : Form
    {
        private int ticketPrice; // Giá vé nhận từ form TicketManagement
        private List<string> selectedSeats = new List<string>();

        public Room2(int price)
        {
            InitializeComponent();
            ticketPrice = price;
        }

        // ======= Khi bấm vào một ghế =======
        private void Seat_Click(object sender, EventArgs e)
        {
            Button seat = sender as Button;
            string seatName = seat.Text;

            // Nếu ghế đã chọn, bỏ chọn
            if (selectedSeats.Contains(seatName))
            {
                selectedSeats.Remove(seatName);
                seat.BackColor = SystemColors.Control;
            }
            else
            {
                selectedSeats.Add(seatName);
                seat.BackColor = Color.LightGreen;
            }
        }

        // ======= Khi bấm nút Đặt vé =======
        private void btn_Book_Ticket_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Bạn chưa chọn ghế nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string seats = string.Join(", ", selectedSeats);
            int totalPrice = selectedSeats.Count * ticketPrice; // ✅ Tính tổng tiền

            MessageBox.Show(
                $"Bạn đã đặt các ghế: {seats}\nTổng tiền: {totalPrice:N0}đ",
                "Xác nhận đặt vé",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Khóa ghế đã đặt
            foreach (Control control in this.Controls)
            {
                if (control is Button seatButton && selectedSeats.Contains(seatButton.Text))
                {
                    seatButton.Enabled = false;
                    seatButton.BackColor = Color.Gray; // ghế đã đặt
                }
            }

            selectedSeats.Clear(); // reset danh sách sau khi đặt vé
        }
    }
}
