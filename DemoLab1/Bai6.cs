using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoLab1
{
    public partial class Bai6 : Form
    {
        public Bai6()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private DateTime? GetDate()
        {
            int d, m;
            if (int.TryParse(cbbox_day.Text, out d) && int.TryParse(cbbox_month.Text, out m))
            {
                try { return new DateTime(2024, m, d); }
                catch { return null; }
            }
            return null;
        }

        private string GetCHD(DateTime date)
        {
            int day = date.Day;
            int month = date.Month;
            switch (month)
            {
                case 1:  
                    return (day >= 21) ? "Bảo Bình" : "Ma Kết";
                case 2:  
                    return (day >= 20) ? "Song Ngư" : "Bảo Bình";
                case 3:  
                    return (day >= 21) ? "Bạch Dương" : "Song Ngư";
                case 4:  
                    return (day >= 21) ? "Kim Ngưu" : "Bạch Dương";
                case 5:  
                    return (day >= 22) ? "Song Tử" : "Kim Ngưu";
                case 6:  
                    return (day >= 22) ? "Cự Giải" : "Song Tử";
                case 7:  
                    return (day >= 23) ? "Sư Tử" : "Cự Giải";
                case 8:  
                    return (day >= 23) ? "Xử Nữ" : "Sư Tử";
                case 9:  
                    return (day >= 24) ? "Thiên Bình" : "Xử Nữ";
                case 10: 
                    return (day >= 24) ? "Thần Nông" : "Thiên Bình";
                case 11: 
                    return (day >= 23) ? "Nhân Mã" : "Thần Nông";
                case 12: 
                    return (day >= 22) ? "Ma Kết" : "Nhân Mã";
                default:
                    return "Không xác định";
            }
        }
        private void bttn_find_Click(object sender, EventArgs e)
        {
            DateTime? date = GetDate();
            if (!date.HasValue) 
            { 
                MessageBox.Show("Ngày tháng không hợp lệ!", "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string clientchd = GetCHD(date.Value);
            txb_chd.Text = clientchd;
        }

        private void bttn_erase_Click(object sender, EventArgs e)
        {
            txb_chd.Clear();
            cbbox_day.SelectedIndex = -1;
            cbbox_month.SelectedIndex = -1;
        }

        private void bttn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
