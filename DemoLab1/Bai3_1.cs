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
    public partial class Bai3_1 : Form
    {
        public Bai3_1()
        {
            InitializeComponent();
        }

        private void btn_erase_bai31_Click(object sender, EventArgs e)
        {
            txb_input_bai31.Clear();
            txb_kq_bai31.Clear();
        }

        private void bttn_exit_bai31_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_read_bai31_Click(object sender, EventArgs e)
        {
            string input = txb_input_bai31.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                txb_kq_bai31.Text = "Vui lòng nhập một số.";
                return;
            }

            bool isNegative = false;
            if (input.StartsWith("+")) input = input.Substring(1);
            if (input.StartsWith("-"))
            {
                isNegative = true;
                input = input.Substring(1);
            }

            if (!input.All(char.IsDigit))
            {
                MessageBox.Show("Sai định dạng!", "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            input = input.TrimStart('0');
            if (input == "") input = "0";

            if (input.Length > 12)
            {
                MessageBox.Show("Quá 12 chữ số!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            long value;
            if (!long.TryParse(input, out value))
            {
                MessageBox.Show("Không thể chuyển sang số!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string rnum = ReadNum(value);
            if (isNegative) rnum = "âm " + rnum;
            txb_kq_bai31.Text = rnum;
        }

        private string ReadNum(long n)
        {
            if (n == 0) return "không";

            string[] units = { "tỷ", "triệu", "nghìn", "" };
            int[] groups = new int[4];
            groups[3] = (int)(n % 1000); n /= 1000;
            groups[2] = (int)(n % 1000); n /= 1000;
            groups[1] = (int)(n % 1000); n /= 1000;
            groups[0] = (int)(n % 1000);

            List<string> parts = new List<string>();
            for (int i = 0; i < 4; i++)
            {
                int g = groups[i];
                if (g != 0)
                {
                    string s = ReadThreeDigits(g, i > 0 && AnyHigherGroupNonZero(groups, i));
                    parts.Add(s + (units[i] == "" ? "" : " " + units[i]));
                }
                else 
                {
                    if (i < 3 && AnyLowerGroupNonZero(groups, i))
                    {
                    }
                }
            }

            return string.Join(" ", parts).Replace("  ", " ").Trim();
        }

        private bool AnyHigherGroupNonZero(int[] groups, int index)
        {
            for (int i = index + 1; i < groups.Length; i++)
                if (groups[i] != 0) return true;
            return false;
        }

        private bool AnyLowerGroupNonZero(int[] groups, int index)
        {
            for (int i = index + 1; i < groups.Length; i++)
                if (groups[i] != 0) return true;
            return false;
        }
        
        private string ReadThreeDigits(int num, bool forceLeadingZeroHandling)
        {
            int hundreds = num / 100;
            int tens = (num / 10) % 10;
            int units = num % 10;

            List<string> result = new List<string>();
            if (hundreds > 0)
            {
                result.Add(NumToWord(hundreds));
                result.Add("trăm");
            }
            else
            {
            }

            if (tens > 1)
            {
                result.Add(NumToWord(tens));
                result.Add("mươi");
                if (units == 1)
                {
                    result.Add("mốt");
                }
                else if (units == 4)
                {
                    result.Add("bốn");
                }
                else if (units == 5)
                {
                    result.Add("năm");
                }
                else if (units > 0)
                {
                    result.Add(NumToWord(units));
                }
            }
            else if (tens == 1)
            {
                result.Add("mười");
                if (units == 0)
                {
                }
                else if (units == 5)
                {
                    result.Add("năm");
                }
                else
                {
                    result.Add(NumToWord(units));
                }
            }
            else 
            {
                if (units > 0)
                {
                    if (hundreds > 0)
                    {
                        result.Add("linh");
                        if (units == 5)
                            result.Add("năm");
                        else
                            result.Add(NumToWord(units));
                    }
                    else
                    {
                        result.Add(NumToWord(units));
                    }
                }
                else
                {
                }
            }

            return string.Join(" ", result).Replace("  ", " ").Trim();
        }

        private string NumToWord(int d)
        {
            switch (d)
            {
                case 0: return "không";
                case 1: return "một";
                case 2: return "hai";
                case 3: return "ba";
                case 4: return "bốn";
                case 5: return "năm";
                case 6: return "sáu";
                case 7: return "bảy";
                case 8: return "tám";
                case 9: return "chín";
                default: return "";
            }
        }

    }
}
