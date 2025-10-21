using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization; 
using System.Windows.Forms;

namespace DemoLab1
{
    public partial class Bai7 : Form
    {
        public Bai7()
        {
            InitializeComponent();
        }

        private void bttn_erase_Click(object sender, EventArgs e)
        {
            txb_input.Clear();
            txb_output.Clear();
        }

        private void bttn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bttn_find_Click(object sender, EventArgs e)
        {
            string input = txb_input.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] parts = input.Split(',');
            if (parts.Length < 2)
            {
                MessageBox.Show("Sai format!!!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = parts[0].Trim();
            List<double> scores = new List<double>();

            for (int i = 1; i < parts.Length; i++)
            {
                string scoreText = parts[i].Trim();
                scoreText = scoreText.Replace(',', '.');

                double score;
                if (!double.TryParse(scoreText, NumberStyles.Any, CultureInfo.InvariantCulture, out score) || score < 0 || score > 10)
                {
                    MessageBox.Show($"Sai format!!!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                scores.Add(score);
            }

            txb_output.Clear();
            txb_output.AppendText(" Chúc mừng! Bạn đã nhập đúng format!\r\n\r\n");
            txb_output.AppendText($"Họ và tên: {name}\r\n");

            for (int i = 0; i < scores.Count; i++)
            {
                txb_output.AppendText($"Môn {i + 1}: {scores[i]}\r\n");
            }

            double avg = scores.Average();
            double max = scores.Max();
            double min = scores.Min();
            int pass = scores.Count(s => s >= 5);
            int fail = scores.Count - pass;

            string rank;
            if (avg >= 8 && scores.All(s => s >= 6.5))
                rank = "Giỏi";
            else if (avg >= 6.5 && scores.All(s => s >= 5))
                rank = "Khá";
            else if (avg >= 5 && scores.All(s => s >= 3.5))
                rank = "Trung bình";
            else if (avg >= 3.5 && scores.All(s => s >= 2))
                rank = "Yếu";
            else
                rank = "Kém";

            txb_output.AppendText("\r\n Kết quả:\r\n");
            txb_output.AppendText($"Điểm trung bình: {avg:F2}\r\n");
            txb_output.AppendText($"Môn cao nhất: {max}\r\n");
            txb_output.AppendText($"Môn thấp nhất: {min}\r\n");
            txb_output.AppendText($"Số môn đậu: {pass}\r\n");
            txb_output.AppendText($"Số môn rớt: {fail}\r\n");
            txb_output.AppendText($"Xếp loại: {rank}\r\n");
        }
    }
}
