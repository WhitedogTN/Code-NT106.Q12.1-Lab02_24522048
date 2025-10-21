using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoLab1
{
    public partial class Bai8 : Form
    {
        public Bai8()
        {
            InitializeComponent();
        }

        private void bttn_erase_Click(object sender, EventArgs e)
        {
            txb_input.Clear();
            listbox_food.Items.Clear();
            txb_chosenfood.Clear();
            bttn_find.Enabled = true;
        }

        private void bttn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Bai7_Load(object sender, EventArgs e)
        {
        }

        private void bttn_add_Click(object sender, EventArgs e)
        {
            string text = txb_input.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Vui lòng nhập nội dung!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (text.Any(char.IsDigit))
            {
                MessageBox.Show("Nội dung không được chứa số!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (Regex.IsMatch(text, @"[^a-zA-ZÀ-ỹ\s]"))
            {
                MessageBox.Show("Không được nhập ký tự đặc biệt!", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            listbox_food.Items.Add(text);
            txb_input.Clear();
        }

        private void bttn_find_Click(object sender, EventArgs e)
        {
            bttn_again.Enabled = false;

            Random randomfood = new Random();
            int num = randomfood.Next(0, listbox_food.Items.Count);
            listbox_food.SelectedIndex = num;
            string selectedfood = listbox_food.Items[num].ToString();
            txb_chosenfood.Text = selectedfood;
            listbox_food.ClearSelected();
            listbox_food.SelectedIndex = -1;

            bttn_find.Enabled = false;
        }


        private void bttn_again_Click(object sender, EventArgs e)
        {

        }
    }
}
