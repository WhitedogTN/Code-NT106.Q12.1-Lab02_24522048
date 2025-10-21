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
    public partial class Bai5 : Form
    {
        public Bai5()
        {
            InitializeComponent();
        }

        private void Bai5_Load(object sender, EventArgs e)
        {

        }

        private void bttn_cal_Click(object sender, EventArgs e)
        {
            var selecOp = cbbox_choose.SelectedItem as string;
            if (!int.TryParse(txb_inputa.Text.Trim(), out int a))
            {
                MessageBox.Show("Giá trị A không hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txb_inputb.Text.Trim(), out int b))
            {
                MessageBox.Show("Giá trị B không hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selecOp == "Bảng cửu chương")
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 1; i <= 10; i++)
                    sb.AppendLine($"{b} x {i} - {a} x {i} = {(b - a) * i}");
                txb_res.Text = sb.ToString();
            }

            else if (selecOp == "Tính toán giá trị")
            {
                var sb = new System.Text.StringBuilder();
                double respow = 0;
                double res1 = 0;

                if (b - a >= 0)
                {
                    int n = (int)(b - a);
                    res1 = 1;
                    for (int i = 1; i <= n; i++)
                    {
                        res1 *= i;
                    }
                    sb.AppendLine($"({b} - {a})! = {res1}");
                    for (int i = 1; i <= b; i++)
                    {
                        respow += Math.Pow(a, i);
                    }
                    sb.AppendLine($"a^1 + ... + a^{b} = {respow}");
                }
                else
                {
                    sb.AppendLine("Giai thừa không thể có giá trị âm!");
                    for (int i = 1; i <= b; i++)
                    {
                        respow += Math.Pow(a, i);
                    }
                    sb.AppendLine($"a^1 + ... + a^{b} = {respow}");
                }
                    txb_res.Text = sb.ToString();
            }

        }

        private void bttn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bttn_erase_Click(object sender, EventArgs e)
        {
            txb_inputa.Clear();
            txb_inputb.Clear();
            cbbox_choose.SelectedIndex = -1;
            txb_res.Clear();
        }
    }
}
