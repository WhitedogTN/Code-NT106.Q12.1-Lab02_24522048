namespace DemoLab1
{
    partial class Bai6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbbox_month = new System.Windows.Forms.ComboBox();
            this.cbbox_day = new System.Windows.Forms.ComboBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.bttn_find = new System.Windows.Forms.Button();
            this.bttn_erase = new System.Windows.Forms.Button();
            this.bttn_exit = new System.Windows.Forms.Button();
            this.txb_chd = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(218, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tra cứu cung hoàng đạo";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbbox_month);
            this.groupBox1.Controls.Add(this.cbbox_day);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(91, 77);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(389, 95);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ngày tháng sinh";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // cbbox_month
            // 
            this.cbbox_month.FormattingEnabled = true;
            this.cbbox_month.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cbbox_month.Location = new System.Drawing.Point(230, 48);
            this.cbbox_month.Name = "cbbox_month";
            this.cbbox_month.Size = new System.Drawing.Size(122, 37);
            this.cbbox_month.TabIndex = 3;
            // 
            // cbbox_day
            // 
            this.cbbox_day.FormattingEnabled = true;
            this.cbbox_day.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31"});
            this.cbbox_day.Location = new System.Drawing.Point(27, 48);
            this.cbbox_day.Name = "cbbox_day";
            this.cbbox_day.Size = new System.Drawing.Size(122, 37);
            this.cbbox_day.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(103, 267);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(190, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "Cung hoàng đạo";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // bttn_find
            // 
            this.bttn_find.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_find.Location = new System.Drawing.Point(546, 125);
            this.bttn_find.Name = "bttn_find";
            this.bttn_find.Size = new System.Drawing.Size(184, 58);
            this.bttn_find.TabIndex = 4;
            this.bttn_find.Text = "Tra cứu";
            this.bttn_find.UseVisualStyleBackColor = true;
            this.bttn_find.Click += new System.EventHandler(this.bttn_find_Click);
            // 
            // bttn_erase
            // 
            this.bttn_erase.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_erase.Location = new System.Drawing.Point(546, 228);
            this.bttn_erase.Name = "bttn_erase";
            this.bttn_erase.Size = new System.Drawing.Size(184, 58);
            this.bttn_erase.TabIndex = 5;
            this.bttn_erase.Text = "Xóa";
            this.bttn_erase.UseVisualStyleBackColor = true;
            this.bttn_erase.Click += new System.EventHandler(this.bttn_erase_Click);
            // 
            // bttn_exit
            // 
            this.bttn_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_exit.Location = new System.Drawing.Point(546, 336);
            this.bttn_exit.Name = "bttn_exit";
            this.bttn_exit.Size = new System.Drawing.Size(184, 58);
            this.bttn_exit.TabIndex = 6;
            this.bttn_exit.Text = "Thoát";
            this.bttn_exit.UseVisualStyleBackColor = true;
            this.bttn_exit.Click += new System.EventHandler(this.bttn_exit_Click);
            // 
            // txb_chd
            // 
            this.txb_chd.Enabled = false;
            this.txb_chd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_chd.Location = new System.Drawing.Point(108, 319);
            this.txb_chd.Name = "txb_chd";
            this.txb_chd.Size = new System.Drawing.Size(234, 35);
            this.txb_chd.TabIndex = 7;
            // 
            // Bai6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txb_chd);
            this.Controls.Add(this.bttn_exit);
            this.Controls.Add(this.bttn_erase);
            this.Controls.Add(this.bttn_find);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "Bai6";
            this.Text = "Bai6";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbbox_month;
        private System.Windows.Forms.ComboBox cbbox_day;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button bttn_find;
        private System.Windows.Forms.Button bttn_erase;
        private System.Windows.Forms.Button bttn_exit;
        private System.Windows.Forms.TextBox txb_chd;
    }
}