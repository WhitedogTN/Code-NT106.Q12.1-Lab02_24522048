namespace DemoLab1
{
    partial class Bai5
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
            this.label3 = new System.Windows.Forms.Label();
            this.txb_inputa = new System.Windows.Forms.TextBox();
            this.txb_inputb = new System.Windows.Forms.TextBox();
            this.cbbox_choose = new System.Windows.Forms.ComboBox();
            this.bttn_cal = new System.Windows.Forms.Button();
            this.bttn_exit = new System.Windows.Forms.Button();
            this.bttn_erase = new System.Windows.Forms.Button();
            this.gbox_res = new System.Windows.Forms.GroupBox();
            this.txb_res = new System.Windows.Forms.TextBox();
            this.gbox_res.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(271, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(250, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tính kết quả";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(74, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nhập A";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(421, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Nhập B";
            // 
            // txb_inputa
            // 
            this.txb_inputa.Location = new System.Drawing.Point(161, 75);
            this.txb_inputa.Name = "txb_inputa";
            this.txb_inputa.Size = new System.Drawing.Size(206, 26);
            this.txb_inputa.TabIndex = 3;
            // 
            // txb_inputb
            // 
            this.txb_inputb.Location = new System.Drawing.Point(529, 75);
            this.txb_inputb.Name = "txb_inputb";
            this.txb_inputb.Size = new System.Drawing.Size(206, 26);
            this.txb_inputb.TabIndex = 4;
            // 
            // cbbox_choose
            // 
            this.cbbox_choose.FormattingEnabled = true;
            this.cbbox_choose.Items.AddRange(new object[] {
            "Bảng cửu chương",
            "Tính toán giá trị"});
            this.cbbox_choose.Location = new System.Drawing.Point(279, 142);
            this.cbbox_choose.Name = "cbbox_choose";
            this.cbbox_choose.Size = new System.Drawing.Size(250, 28);
            this.cbbox_choose.TabIndex = 5;
            // 
            // bttn_cal
            // 
            this.bttn_cal.Location = new System.Drawing.Point(55, 228);
            this.bttn_cal.Name = "bttn_cal";
            this.bttn_cal.Size = new System.Drawing.Size(207, 51);
            this.bttn_cal.TabIndex = 6;
            this.bttn_cal.Text = "Tính toán";
            this.bttn_cal.UseVisualStyleBackColor = true;
            this.bttn_cal.Click += new System.EventHandler(this.bttn_cal_Click);
            // 
            // bttn_exit
            // 
            this.bttn_exit.Location = new System.Drawing.Point(411, 228);
            this.bttn_exit.Name = "bttn_exit";
            this.bttn_exit.Size = new System.Drawing.Size(134, 51);
            this.bttn_exit.TabIndex = 7;
            this.bttn_exit.Text = "Thoát";
            this.bttn_exit.UseVisualStyleBackColor = true;
            this.bttn_exit.Click += new System.EventHandler(this.bttn_exit_Click);
            // 
            // bttn_erase
            // 
            this.bttn_erase.Location = new System.Drawing.Point(596, 228);
            this.bttn_erase.Name = "bttn_erase";
            this.bttn_erase.Size = new System.Drawing.Size(139, 51);
            this.bttn_erase.TabIndex = 8;
            this.bttn_erase.Text = "Xóa";
            this.bttn_erase.UseVisualStyleBackColor = true;
            this.bttn_erase.Click += new System.EventHandler(this.bttn_erase_Click);
            // 
            // gbox_res
            // 
            this.gbox_res.Controls.Add(this.txb_res);
            this.gbox_res.Location = new System.Drawing.Point(55, 301);
            this.gbox_res.Name = "gbox_res";
            this.gbox_res.Size = new System.Drawing.Size(680, 261);
            this.gbox_res.TabIndex = 9;
            this.gbox_res.TabStop = false;
            this.gbox_res.Text = "KẾT QUẢ";
            // 
            // txb_res
            // 
            this.txb_res.Location = new System.Drawing.Point(0, 25);
            this.txb_res.Multiline = true;
            this.txb_res.Name = "txb_res";
            this.txb_res.Size = new System.Drawing.Size(680, 235);
            this.txb_res.TabIndex = 0;
            // 
            // Bai5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 592);
            this.Controls.Add(this.gbox_res);
            this.Controls.Add(this.bttn_erase);
            this.Controls.Add(this.bttn_exit);
            this.Controls.Add(this.bttn_cal);
            this.Controls.Add(this.cbbox_choose);
            this.Controls.Add(this.txb_inputb);
            this.Controls.Add(this.txb_inputa);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Bai5";
            this.Text = "Bai5";
            this.Load += new System.EventHandler(this.Bai5_Load);
            this.gbox_res.ResumeLayout(false);
            this.gbox_res.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txb_inputa;
        private System.Windows.Forms.TextBox txb_inputb;
        private System.Windows.Forms.ComboBox cbbox_choose;
        private System.Windows.Forms.Button bttn_cal;
        private System.Windows.Forms.Button bttn_exit;
        private System.Windows.Forms.Button bttn_erase;
        private System.Windows.Forms.GroupBox gbox_res;
        private System.Windows.Forms.TextBox txb_res;
    }
}