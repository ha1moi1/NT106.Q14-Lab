using Lab1.Forms._4._TicketManagement;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab1
{
    public partial class TicketManagement : Form
    {
        private bool filmChoose = false;
        private string selectedFilmName = "";
        private int ticketPrice = 0;
        private int selectedRoom = 0;

        private PictureBox currentSelectedPictureBox = null; // Lưu ảnh đang được chọn

        public TicketManagement()
        {
            InitializeComponent();
            btnChooseSeat.Enabled = false;
            btnRoom1.Enabled = btnRoom2.Enabled = btnRoom3.Enabled = false;
        }

        // ======= Sự kiện click vào ảnh phim =======
        private void pbDaoPhoVaPiano_Click(object sender, EventArgs e)
        {
            SelectFilm("Đảo Phố Và Piano", pbDaoPhoVaPiano);
        }

        private void pbMai_Click(object sender, EventArgs e)
        {
            SelectFilm("Mai", pbMai);
        }

        private void pbMuaDo_Click(object sender, EventArgs e)
        {
            SelectFilm("Mùa Đỏ", pbMuaDo);
        }

        private void pbGapLaiChiBau_Click(object sender, EventArgs e)
        {
            SelectFilm("Gặp Lại Chị Bầu", pbGapLaiChiBau);
        }

        private void pbAvengerEndGame_Click(object sender, EventArgs e)
        {
            SelectFilm("Tarot", pbAvengerEndGame);
        }

        // ======= Hàm xử lý chọn phim =======
        private void SelectFilm(string filmName, PictureBox selectedPictureBox)
        {
            selectedFilmName = filmName;
            filmChoose = true;

            // Bỏ viền của phim trước đó (nếu có)
            if (currentSelectedPictureBox != null)
            {
                currentSelectedPictureBox.Paint -= DrawBorder;
                currentSelectedPictureBox.Invalidate();
            }

            // Gán viền cho phim được chọn
            currentSelectedPictureBox = selectedPictureBox;
            currentSelectedPictureBox.Paint += DrawBorder;
            currentSelectedPictureBox.Invalidate();

            // Cập nhật giá vé và phòng chiếu tương ứng
            switch (filmName)
            {
                case "Đảo Phố Và Piano":
                    ticketPrice = 45000;
                    btnRoom1.Enabled = btnRoom2.Enabled = btnRoom3.Enabled = true;
                    break;
                case "Mai":
                    ticketPrice = 100000;
                    btnRoom2.Enabled = btnRoom3.Enabled = true;
                    btnRoom1.Enabled = false;
                    break;
                case "Mùa Đỏ":
                    ticketPrice = 120000;
                    btnRoom1.Enabled = btnRoom2.Enabled = true;
                    btnRoom3.Enabled = false;
                    break;
                case "Gặp Lại Chị Bầu":
                    ticketPrice = 70000;
                    btnRoom1.Enabled = true;
                    btnRoom2.Enabled = btnRoom3.Enabled = false;
                    break;
                case "Tarot":
                    ticketPrice = 90000;
                    btnRoom3.Enabled = true;
                    btnRoom1.Enabled = btnRoom2.Enabled = false;
                    break;
            }

            btnChooseSeat.Enabled = true;
            selectedRoom = 0;
        }

        // ======= Hàm vẽ border vàng quanh ảnh =======
        private void DrawBorder(object sender, PaintEventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            int borderThickness = 4;
            Color borderColor = Color.Gold;
            using (Pen pen = new Pen(borderColor, borderThickness))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    new Rectangle(
                        borderThickness / 2,
                        borderThickness / 2,
                        pb.Width - borderThickness,
                        pb.Height - borderThickness
                    )
                );
            }
        }

        // ======= Khi bấm nút chọn ghế =======
        private void btnChooseSeat_Click(object sender, EventArgs e)
        {
            if (!filmChoose)
            {
                MessageBox.Show("Vui lòng chọn phim trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedRoom == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng chiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hiển thị thông tin phim
            MessageBox.Show(
                $"🎬 Phim: {selectedFilmName}\n🏢 Phòng chiếu: {selectedRoom}\n💰 Giá vé: {ticketPrice:N0}đ",
                "Chọn ghế"
            );

            // Mở form tương ứng
            Form roomForm = null;
            switch (selectedRoom)
            {
                case 1:
                    roomForm = new Room1(ticketPrice);
                    break;
                case 2:
                    roomForm = new Room2(ticketPrice);
                    break;
                case 3:
                    roomForm = new Room3(ticketPrice);
                    break;
            }


            if (roomForm != null)
            {
                this.Hide(); // Ẩn form hiện tại
                roomForm.ShowDialog(); // Mở form phòng chiếu
                this.Show(); // Hiện lại sau khi đóng form phòng chiếu
            }
        }


        // ======= Các nút chọn phòng chiếu =======
        private void btnRoom1_Click(object sender, EventArgs e)
        {
            selectedRoom = 1;
            MessageBox.Show("Bạn đã chọn phòng chiếu số 1", "Phòng chiếu");
        }

        private void btnRoom2_Click(object sender, EventArgs e)
        {
            selectedRoom = 2;
            MessageBox.Show("Bạn đã chọn phòng chiếu số 2", "Phòng chiếu");
        }

        private void btnRoom3_Click(object sender, EventArgs e)
        {
            selectedRoom = 3;
            MessageBox.Show("Bạn đã chọn phòng chiếu số 3", "Phòng chiếu");
        }
    }
}
