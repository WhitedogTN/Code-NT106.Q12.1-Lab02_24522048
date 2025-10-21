namespace DemoLab1
{
    partial class Bai8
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
            this.txb_input = new System.Windows.Forms.TextBox();
            this.bttn_add = new System.Windows.Forms.Button();
            this.bttn_find = new System.Windows.Forms.Button();
            this.bttn_erase = new System.Windows.Forms.Button();
            this.bttn_exit = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txb_chosenfood = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.listbox_food = new System.Windows.Forms.ListBox();
            this.bttn_again = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(296, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "ĂN GÌ HÔM NAY?";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Món ăn bạn thích";
            // 
            // txb_input
            // 
            this.txb_input.Location = new System.Drawing.Point(12, 122);
            this.txb_input.Name = "txb_input";
            this.txb_input.Size = new System.Drawing.Size(355, 26);
            this.txb_input.TabIndex = 3;
            // 
            // bttn_add
            // 
            this.bttn_add.Location = new System.Drawing.Point(186, 181);
            this.bttn_add.Name = "bttn_add";
            this.bttn_add.Size = new System.Drawing.Size(127, 45);
            this.bttn_add.TabIndex = 4;
            this.bttn_add.Text = "Thêm";
            this.bttn_add.UseVisualStyleBackColor = true;
            this.bttn_add.Click += new System.EventHandler(this.bttn_add_Click);
            // 
            // bttn_find
            // 
            this.bttn_find.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_find.Location = new System.Drawing.Point(56, 269);
            this.bttn_find.Name = "bttn_find";
            this.bttn_find.Size = new System.Drawing.Size(127, 45);
            this.bttn_find.TabIndex = 4;
            this.bttn_find.Text = "Tìm món";
            this.bttn_find.UseVisualStyleBackColor = true;
            this.bttn_find.Click += new System.EventHandler(this.bttn_find_Click);
            // 
            // bttn_erase
            // 
            this.bttn_erase.Location = new System.Drawing.Point(337, 269);
            this.bttn_erase.Name = "bttn_erase";
            this.bttn_erase.Size = new System.Drawing.Size(127, 45);
            this.bttn_erase.TabIndex = 5;
            this.bttn_erase.Text = "Xóa";
            this.bttn_erase.UseVisualStyleBackColor = true;
            this.bttn_erase.Click += new System.EventHandler(this.bttn_erase_Click);
            // 
            // bttn_exit
            // 
            this.bttn_exit.Location = new System.Drawing.Point(584, 269);
            this.bttn_exit.Name = "bttn_exit";
            this.bttn_exit.Size = new System.Drawing.Size(127, 45);
            this.bttn_exit.TabIndex = 6;
            this.bttn_exit.Text = "Thoát";
            this.bttn_exit.UseVisualStyleBackColor = true;
            this.bttn_exit.Click += new System.EventHandler(this.bttn_exit_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(111, 339);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(142, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Món ăn hôm nay là";
            // 
            // txb_chosenfood
            // 
            this.txb_chosenfood.Enabled = false;
            this.txb_chosenfood.Location = new System.Drawing.Point(65, 379);
            this.txb_chosenfood.Name = "txb_chosenfood";
            this.txb_chosenfood.Size = new System.Drawing.Size(248, 26);
            this.txb_chosenfood.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(489, 339);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(222, 20);
            this.label4.TabIndex = 9;
            this.label4.Text = "Bạn không thích món ăn trên?";
            // 
            // listbox_food
            // 
            this.listbox_food.FormattingEnabled = true;
            this.listbox_food.ItemHeight = 20;
            this.listbox_food.Items.AddRange(new object[] {
            "Bún riêu",
            "Cơm tấm",
            "Phở",
            "Bún bò",
            "Mì cay"});
            this.listbox_food.Location = new System.Drawing.Point(421, 99);
            this.listbox_food.Name = "listbox_food";
            this.listbox_food.Size = new System.Drawing.Size(301, 144);
            this.listbox_food.TabIndex = 11;
            // 
            // bttn_again
            // 
            this.bttn_again.Location = new System.Drawing.Point(531, 371);
            this.bttn_again.Name = "bttn_again";
            this.bttn_again.Size = new System.Drawing.Size(140, 43);
            this.bttn_again.TabIndex = 12;
            this.bttn_again.Text = "Chọn lại";
            this.bttn_again.UseVisualStyleBackColor = true;
            this.bttn_again.Click += new System.EventHandler(this.bttn_again_Click);
            // 
            // Bai7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bttn_again);
            this.Controls.Add(this.listbox_food);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txb_chosenfood);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.bttn_exit);
            this.Controls.Add(this.bttn_erase);
            this.Controls.Add(this.bttn_find);
            this.Controls.Add(this.bttn_add);
            this.Controls.Add(this.txb_input);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Bai7";
            this.Text = "Bai7";
            this.Load += new System.EventHandler(this.Bai7_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txb_input;
        private System.Windows.Forms.Button bttn_add;
        private System.Windows.Forms.Button bttn_find;
        private System.Windows.Forms.Button bttn_erase;
        private System.Windows.Forms.Button bttn_exit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txb_chosenfood;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox listbox_food;
        private System.Windows.Forms.Button bttn_again;
    }
}