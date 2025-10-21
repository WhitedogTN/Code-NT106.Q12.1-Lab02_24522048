using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoLab1
{
    public partial class Bai4 : Form
    {
        public Bai4()
        {
            InitializeComponent();
            InitData();
            InitEvents();
        }

        private void bttn_name_TextChanged(object sender, EventArgs e)
        {

        }
        private HashSet<string> bookedSeats = new HashSet<string>();
        private Dictionary<string, (double basePrice, List<string> cinemas)> films;

  
        private void InitData()
        {
            films = new Dictionary<string, (double, List<string>)>
            {
                { "Đào, phở và piano", (45000, new List<string>{ "1", "2", "3" }) },
                { "Mai", (100000, new List<string>{ "2", "3" }) },
                { "Gặp lại chị bầu", (70000, new List<string>{ "1" }) },
                { "Tarot", (90000, new List<string>{ "3" }) }
            };

            cbbox_film.Items.AddRange(films.Keys.ToArray());
        }

        private void InitEvents()
        {
            cbbox_film.SelectedIndexChanged += cbbox_film_SelectedIndexChanged;
            bttn_confirm.Click += bttn_confirm_Click;
            bttn_erase.Click += bttn_erase_Click;
            bttn_exit.Click += (s, e) => this.Close();
        }
        private void cbbox_film_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbox_cinema.Items.Clear();

            if (cbbox_film.SelectedItem != null)
            {
                var selectedFilm = cbbox_film.SelectedItem.ToString();
                var cinemas = films[selectedFilm].cinemas;
                cbbox_cinema.Items.AddRange(cinemas.ToArray());
                cbbox_cinema.SelectedIndex = 0;
            }
        }
        private void bttn_confirm_Click(object sender, EventArgs e)
        {
            string name = bttn_name.Text.Trim();
            string film = cbbox_film.SelectedItem?.ToString();
            string cinema = cbbox_cinema.SelectedItem?.ToString();
            var seats = checkedListBox1.CheckedItems.Cast<string>().ToList();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (film == null || cinema == null)
            {
                MessageBox.Show("Vui lòng chọn phim và rạp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một chỗ ngồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seats.Count > 2)
            {
                MessageBox.Show("Không thể chọn nhiều hơn 2 vé!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var seat in seats)
            {
                if (bookedSeats.Contains($"{cinema}-{seat}"))
                {
                    MessageBox.Show($"Ghế {seat} tại phòng {cinema} đã được bán!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            double basePrice = films[film].basePrice;
            double total = 0;

            foreach (var seat in seats)
            {
                double seatPrice = GetSeatPrice(seat, basePrice);
                total += seatPrice;
            }

            foreach (var seat in seats)
            {
                bookedSeats.Add($"{cinema}-{seat}");
            }

            txb_info.Clear();
            txb_info.AppendText($"Khách hàng: {name}\r\n");
            txb_info.AppendText($"Phim: {film}\r\n");
            txb_info.AppendText($"Phòng chiếu: {cinema}\r\n");
            txb_info.AppendText("Ghế đã chọn: " + string.Join(", ", seats) + "\r\n");
            txb_info.AppendText($"Tổng tiền: {total:N0} đ\r\n");
            txb_info.AppendText("-----------------------------\r\n");
            txb_info.AppendText("Cảm ơn quý khách đã mua vé!");

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                string seat = checkedListBox1.Items[i].ToString();
                if (bookedSeats.Contains($"{cinema}-{seat}"))
                {
                    checkedListBox1.SetItemCheckState(i, CheckState.Indeterminate);
                    checkedListBox1.SetItemChecked(i, false);
                    checkedListBox1.SetItemCheckState(i, CheckState.Indeterminate);
                }
            }
        }
        private double GetSeatPrice(string seat, double basePrice)
        {
            string[] vipSeats = { "B2", "B3", "B4" };
            string[] regularSeats = { "A2", "A3", "A4", "C2", "C3", "C4" };
            string[] cheapSeats = { "A1", "A5", "C1", "C5" };

            if (vipSeats.Contains(seat))
                return basePrice * 2;
            else if (regularSeats.Contains(seat))
                return basePrice;
            else if (cheapSeats.Contains(seat))
                return basePrice / 4;
            else
                return basePrice;
        }

        private void bttn_erase_Click(object sender, EventArgs e)
        {
            bttn_name.Clear();
            cbbox_film.SelectedIndex = -1;
            cbbox_cinema.Items.Clear();
            foreach (int i in checkedListBox1.CheckedIndices)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
            txb_info.Clear();
        }

        private void cbbox_film_SelectedIndexChanged_1(object sender, EventArgs e)
        {
        }

        private void cbbox_cinema_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
