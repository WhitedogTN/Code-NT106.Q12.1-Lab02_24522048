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
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void read_bai3_Click(object sender, EventArgs e)
        {
            string temp = "";
            if (int.TryParse(tb_input_bai3.Text, out int num) && (num >= 0 && num <=9))
            {
                switch(num)
                {
                    case 0:
                        temp = "Không";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 1:
                        temp = "Một";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 2:
                        temp = "Hai";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 3:
                        temp = "Ba";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 4:
                        temp = "Bốn";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 5:
                        temp = "Năm";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 6:
                        temp = "Sáu";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 7:
                        temp = "Bảy";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 8:
                        temp = "Tám";
                        tb_kq_bai3.Text = temp;
                        break;
                    case 9:
                        temp = "Chín";
                        tb_kq_bai3.Text = temp;
                        break;
                }
            }
            else
            {
                MessageBox.Show("Dữ liệu nhập vào không hợp lệ!", "Warning!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void erase_bai3_Click(object sender, EventArgs e)
        {
            tb_input_bai3.Clear();
            tb_kq_bai3.Clear();
        }

        private void exit_bai3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tb_input_bai3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
