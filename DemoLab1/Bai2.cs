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
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void find_bai2_Click(object sender, EventArgs e)
        {
            if (double.TryParse(tb_s1_bai2.Text, out double number1) && double.TryParse(tb_s2_bai2.Text, out double number2) && double.TryParse(tb_s3_bai2.Text, out double number3))
            {
                double tempmax = Math.Max(number1, Math.Max(number2, number3));
                tb_max_bai2.Text = tempmax.ToString();
                double tempmin = Math.Min(number1, Math.Min(number2, number3));
                tb_min_bai2.Text = tempmin.ToString();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập số!", "Warning!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void erase_bai2_Click(object sender, EventArgs e)
        {
            tb_s1_bai2.Clear();
            tb_s2_bai2.Clear();
            tb_s3_bai2.Clear();
            tb_max_bai2.Clear();
            tb_min_bai2.Clear();
        }

        private void exit_bai2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Bai2_Load(object sender, EventArgs e)
        {

        }

        private void stn1_bai2_Click(object sender, EventArgs e)
        {

        }

        private void tb_s1_bai2_TextChanged(object sender, EventArgs e)
        {

        }

        private void stn2_bai2_Click(object sender, EventArgs e)
        {

        }

        private void tb_s2_bai2_TextChanged(object sender, EventArgs e)
        {

        }

        private void stn3_bai2_Click(object sender, EventArgs e)
        {

        }

        private void tb_s3_bai2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
