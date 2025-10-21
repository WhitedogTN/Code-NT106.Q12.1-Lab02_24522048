namespace DemoLab1
{
    partial class Bai4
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
            this.label2 = new System.Windows.Forms.Label();
            this.bttn_name = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.bttn_confirm = new System.Windows.Forms.Button();
            this.bttn_erase = new System.Windows.Forms.Button();
            this.bttn_exit = new System.Windows.Forms.Button();
            this.txb_info = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbbox_film = new System.Windows.Forms.ComboBox();
            this.cbbox_cinema = new System.Windows.Forms.ComboBox();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên khách hàng";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(397, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(303, 36);
            this.label2.TabIndex = 1;
            this.label2.Text = "MUA VÉ XEM PHIM";
            // 
            // bttn_name
            // 
            this.bttn_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_name.Location = new System.Drawing.Point(187, 90);
            this.bttn_name.Name = "bttn_name";
            this.bttn_name.Size = new System.Drawing.Size(291, 30);
            this.bttn_name.TabIndex = 2;
            this.bttn_name.TextChanged += new System.EventHandler(this.bttn_name_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "Bộ phim";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 264);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Rạp chiếu";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(27, 356);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 25);
            this.label5.TabIndex = 5;
            this.label5.Text = "Chỗ ngồi";
            // 
            // bttn_confirm
            // 
            this.bttn_confirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_confirm.Location = new System.Drawing.Point(501, 330);
            this.bttn_confirm.Name = "bttn_confirm";
            this.bttn_confirm.Size = new System.Drawing.Size(146, 51);
            this.bttn_confirm.TabIndex = 6;
            this.bttn_confirm.Text = "Xác nhận";
            this.bttn_confirm.UseVisualStyleBackColor = true;
            // 
            // bttn_erase
            // 
            this.bttn_erase.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_erase.Location = new System.Drawing.Point(717, 330);
            this.bttn_erase.Name = "bttn_erase";
            this.bttn_erase.Size = new System.Drawing.Size(146, 51);
            this.bttn_erase.TabIndex = 7;
            this.bttn_erase.Text = "Xóa";
            this.bttn_erase.UseVisualStyleBackColor = true;
            // 
            // bttn_exit
            // 
            this.bttn_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_exit.Location = new System.Drawing.Point(910, 330);
            this.bttn_exit.Name = "bttn_exit";
            this.bttn_exit.Size = new System.Drawing.Size(146, 51);
            this.bttn_exit.TabIndex = 8;
            this.bttn_exit.Text = "Thoát";
            this.bttn_exit.UseVisualStyleBackColor = true;
            // 
            // txb_info
            // 
            this.txb_info.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_info.Location = new System.Drawing.Point(501, 130);
            this.txb_info.Multiline = true;
            this.txb_info.Name = "txb_info";
            this.txb_info.ReadOnly = true;
            this.txb_info.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txb_info.Size = new System.Drawing.Size(573, 159);
            this.txb_info.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(496, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 25);
            this.label6.TabIndex = 10;
            this.label6.Text = "Thông tin vé";
            // 
            // cbbox_film
            // 
            this.cbbox_film.FormattingEnabled = true;
            this.cbbox_film.Location = new System.Drawing.Point(189, 178);
            this.cbbox_film.Name = "cbbox_film";
            this.cbbox_film.Size = new System.Drawing.Size(288, 28);
            this.cbbox_film.TabIndex = 11;
            this.cbbox_film.SelectedIndexChanged += new System.EventHandler(this.cbbox_film_SelectedIndexChanged_1);
            // 
            // cbbox_cinema
            // 
            this.cbbox_cinema.FormattingEnabled = true;
            this.cbbox_cinema.Location = new System.Drawing.Point(190, 265);
            this.cbbox_cinema.Name = "cbbox_cinema";
            this.cbbox_cinema.Size = new System.Drawing.Size(288, 28);
            this.cbbox_cinema.TabIndex = 12;
            this.cbbox_cinema.SelectedIndexChanged += new System.EventHandler(this.cbbox_cinema_SelectedIndexChanged);
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Items.AddRange(new object[] {
            "A1",
            "A2",
            "A3",
            "A4",
            "A5",
            "B1",
            "B2",
            "B3",
            "B4",
            "B5",
            "C1",
            "C2",
            "C3",
            "C4",
            "C5"});
            this.checkedListBox1.Location = new System.Drawing.Point(44, 393);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(447, 165);
            this.checkedListBox1.TabIndex = 13;
            // 
            // Bai4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1086, 580);
            this.Controls.Add(this.checkedListBox1);
            this.Controls.Add(this.cbbox_cinema);
            this.Controls.Add(this.cbbox_film);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txb_info);
            this.Controls.Add(this.bttn_exit);
            this.Controls.Add(this.bttn_erase);
            this.Controls.Add(this.bttn_confirm);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.bttn_name);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Bai4";
            this.Text = "Bai4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox bttn_name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button bttn_confirm;
        private System.Windows.Forms.Button bttn_erase;
        private System.Windows.Forms.Button bttn_exit;
        private System.Windows.Forms.TextBox txb_info;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbbox_film;
        private System.Windows.Forms.ComboBox cbbox_cinema;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
    }
}