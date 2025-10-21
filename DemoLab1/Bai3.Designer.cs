namespace DemoLab1
{
    partial class Bai3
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
            this.tb_input_bai3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_kq_bai3 = new System.Windows.Forms.TextBox();
            this.read_bai3 = new System.Windows.Forms.Button();
            this.erase_bai3 = new System.Windows.Forms.Button();
            this.exit_bai3 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(305, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhập Vào Số Nguyên Từ 0 Đến 9";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tb_input_bai3
            // 
            this.tb_input_bai3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_input_bai3.Location = new System.Drawing.Point(37, 128);
            this.tb_input_bai3.Name = "tb_input_bai3";
            this.tb_input_bai3.Size = new System.Drawing.Size(501, 30);
            this.tb_input_bai3.TabIndex = 1;
            this.tb_input_bai3.TextChanged += new System.EventHandler(this.tb_input_bai3_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Kết quả";
            // 
            // tb_kq_bai3
            // 
            this.tb_kq_bai3.Enabled = false;
            this.tb_kq_bai3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_kq_bai3.Location = new System.Drawing.Point(36, 287);
            this.tb_kq_bai3.Name = "tb_kq_bai3";
            this.tb_kq_bai3.Size = new System.Drawing.Size(218, 30);
            this.tb_kq_bai3.TabIndex = 3;
            // 
            // read_bai3
            // 
            this.read_bai3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.read_bai3.Location = new System.Drawing.Point(624, 113);
            this.read_bai3.Name = "read_bai3";
            this.read_bai3.Size = new System.Drawing.Size(120, 45);
            this.read_bai3.TabIndex = 4;
            this.read_bai3.Text = "Đọc";
            this.read_bai3.UseVisualStyleBackColor = true;
            this.read_bai3.Click += new System.EventHandler(this.read_bai3_Click);
            // 
            // erase_bai3
            // 
            this.erase_bai3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.erase_bai3.Location = new System.Drawing.Point(624, 218);
            this.erase_bai3.Name = "erase_bai3";
            this.erase_bai3.Size = new System.Drawing.Size(120, 45);
            this.erase_bai3.TabIndex = 5;
            this.erase_bai3.Text = "Xóa";
            this.erase_bai3.UseVisualStyleBackColor = true;
            this.erase_bai3.Click += new System.EventHandler(this.erase_bai3_Click);
            // 
            // exit_bai3
            // 
            this.exit_bai3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exit_bai3.Location = new System.Drawing.Point(624, 318);
            this.exit_bai3.Name = "exit_bai3";
            this.exit_bai3.Size = new System.Drawing.Size(120, 45);
            this.exit_bai3.TabIndex = 6;
            this.exit_bai3.Text = "Thoát";
            this.exit_bai3.UseVisualStyleBackColor = true;
            this.exit_bai3.Click += new System.EventHandler(this.exit_bai3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(320, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 36);
            this.label4.TabIndex = 7;
            this.label4.Text = "ĐỌC SỐ";
            // 
            // Bai3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.exit_bai3);
            this.Controls.Add(this.erase_bai3);
            this.Controls.Add(this.read_bai3);
            this.Controls.Add(this.tb_kq_bai3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tb_input_bai3);
            this.Controls.Add(this.label1);
            this.Name = "Bai3";
            this.Text = "Bai3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_input_bai3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_kq_bai3;
        private System.Windows.Forms.Button read_bai3;
        private System.Windows.Forms.Button erase_bai3;
        private System.Windows.Forms.Button exit_bai3;
        private System.Windows.Forms.Label label4;
    }
}