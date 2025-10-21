namespace DemoLab1
{
    partial class Bai1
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
            this.stn1_bai1 = new System.Windows.Forms.Label();
            this.stn2_bai1 = new System.Windows.Forms.Label();
            this.tong_bai1 = new System.Windows.Forms.Label();
            this.textstn1_bai1 = new System.Windows.Forms.TextBox();
            this.textst2_bai1 = new System.Windows.Forms.TextBox();
            this.texttong_bai1 = new System.Windows.Forms.TextBox();
            this.btnttong_bai1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(227, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(364, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "TÍNH TỔNG HAI SỐ NGUYÊN";
            // 
            // stn1_bai1
            // 
            this.stn1_bai1.AutoSize = true;
            this.stn1_bai1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stn1_bai1.Location = new System.Drawing.Point(152, 114);
            this.stn1_bai1.Name = "stn1_bai1";
            this.stn1_bai1.Size = new System.Drawing.Size(112, 25);
            this.stn1_bai1.TabIndex = 1;
            this.stn1_bai1.Text = "Số thứ nhất";
            // 
            // stn2_bai1
            // 
            this.stn2_bai1.AutoSize = true;
            this.stn2_bai1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stn2_bai1.Location = new System.Drawing.Point(152, 196);
            this.stn2_bai1.Name = "stn2_bai1";
            this.stn2_bai1.Size = new System.Drawing.Size(100, 25);
            this.stn2_bai1.TabIndex = 2;
            this.stn2_bai1.Text = "Số thứ hai";
            // 
            // tong_bai1
            // 
            this.tong_bai1.AutoSize = true;
            this.tong_bai1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tong_bai1.Location = new System.Drawing.Point(152, 313);
            this.tong_bai1.Name = "tong_bai1";
            this.tong_bai1.Size = new System.Drawing.Size(58, 25);
            this.tong_bai1.TabIndex = 3;
            this.tong_bai1.Text = "Tổng";
            // 
            // textstn1_bai1
            // 
            this.textstn1_bai1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textstn1_bai1.Location = new System.Drawing.Point(306, 108);
            this.textstn1_bai1.Name = "textstn1_bai1";
            this.textstn1_bai1.Size = new System.Drawing.Size(338, 30);
            this.textstn1_bai1.TabIndex = 4;
            // 
            // textst2_bai1
            // 
            this.textst2_bai1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textst2_bai1.Location = new System.Drawing.Point(306, 196);
            this.textst2_bai1.Name = "textst2_bai1";
            this.textst2_bai1.Size = new System.Drawing.Size(338, 30);
            this.textst2_bai1.TabIndex = 5;
            // 
            // texttong_bai1
            // 
            this.texttong_bai1.AllowDrop = true;
            this.texttong_bai1.Enabled = false;
            this.texttong_bai1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.texttong_bai1.Location = new System.Drawing.Point(306, 310);
            this.texttong_bai1.Name = "texttong_bai1";
            this.texttong_bai1.Size = new System.Drawing.Size(338, 30);
            this.texttong_bai1.TabIndex = 6;
            // 
            // btnttong_bai1
            // 
            this.btnttong_bai1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnttong_bai1.Location = new System.Drawing.Point(337, 247);
            this.btnttong_bai1.Name = "btnttong_bai1";
            this.btnttong_bai1.Size = new System.Drawing.Size(277, 44);
            this.btnttong_bai1.TabIndex = 7;
            this.btnttong_bai1.Text = "Tính tổng";
            this.btnttong_bai1.UseVisualStyleBackColor = true;
            this.btnttong_bai1.Click += new System.EventHandler(this.btnttong_bai1_Click);
            // 
            // Bai1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnttong_bai1);
            this.Controls.Add(this.texttong_bai1);
            this.Controls.Add(this.textst2_bai1);
            this.Controls.Add(this.textstn1_bai1);
            this.Controls.Add(this.tong_bai1);
            this.Controls.Add(this.stn2_bai1);
            this.Controls.Add(this.stn1_bai1);
            this.Controls.Add(this.label1);
            this.Name = "Bai1";
            this.Text = "Bai1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label stn1_bai1;
        private System.Windows.Forms.Label stn2_bai1;
        private System.Windows.Forms.Label tong_bai1;
        private System.Windows.Forms.TextBox textstn1_bai1;
        private System.Windows.Forms.TextBox textst2_bai1;
        private System.Windows.Forms.TextBox texttong_bai1;
        private System.Windows.Forms.Button btnttong_bai1;
    }
}