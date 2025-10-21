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
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        private void btnttong_bai1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textstn1_bai1.Text, out int number1) && int.TryParse(textst2_bai1.Text, out int number2))
            {
                int sum = number1 + number2;
                texttong_bai1.Text = sum.ToString();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập số nguyên!", "Warning!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
