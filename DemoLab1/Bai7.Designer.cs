namespace DemoLab1
{
    partial class Bai7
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
            this.txb_input = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bttn_find = new System.Windows.Forms.Button();
            this.bttn_erase = new System.Windows.Forms.Button();
            this.bttn_exit = new System.Windows.Forms.Button();
            this.txb_output = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(66, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhập thông tin";
            // 
            // txb_input
            // 
            this.txb_input.Location = new System.Drawing.Point(70, 119);
            this.txb_input.Name = "txb_input";
            this.txb_input.Size = new System.Drawing.Size(652, 26);
            this.txb_input.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(266, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(287, 36);
            this.label2.TabIndex = 2;
            this.label2.Text = "Thông tin sinh viên";
            // 
            // bttn_find
            // 
            this.bttn_find.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_find.Location = new System.Drawing.Point(70, 180);
            this.bttn_find.Name = "bttn_find";
            this.bttn_find.Size = new System.Drawing.Size(147, 54);
            this.bttn_find.TabIndex = 3;
            this.bttn_find.Text = "Tìm";
            this.bttn_find.UseVisualStyleBackColor = true;
            this.bttn_find.Click += new System.EventHandler(this.bttn_find_Click);
            // 
            // bttn_erase
            // 
            this.bttn_erase.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_erase.Location = new System.Drawing.Point(330, 180);
            this.bttn_erase.Name = "bttn_erase";
            this.bttn_erase.Size = new System.Drawing.Size(147, 54);
            this.bttn_erase.TabIndex = 4;
            this.bttn_erase.Text = "Xóa";
            this.bttn_erase.UseVisualStyleBackColor = true;
            this.bttn_erase.Click += new System.EventHandler(this.bttn_erase_Click);
            // 
            // bttn_exit
            // 
            this.bttn_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttn_exit.Location = new System.Drawing.Point(575, 180);
            this.bttn_exit.Name = "bttn_exit";
            this.bttn_exit.Size = new System.Drawing.Size(147, 54);
            this.bttn_exit.TabIndex = 5;
            this.bttn_exit.Text = "Thoát";
            this.bttn_exit.UseVisualStyleBackColor = true;
            this.bttn_exit.Click += new System.EventHandler(this.bttn_exit_Click);
            // 
            // txb_output
            // 
            this.txb_output.Location = new System.Drawing.Point(70, 253);
            this.txb_output.Multiline = true;
            this.txb_output.Name = "txb_output";
            this.txb_output.ReadOnly = true;
            this.txb_output.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txb_output.Size = new System.Drawing.Size(651, 170);
            this.txb_output.TabIndex = 6;
            // 
            // Bai7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txb_output);
            this.Controls.Add(this.bttn_exit);
            this.Controls.Add(this.bttn_erase);
            this.Controls.Add(this.bttn_find);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txb_input);
            this.Controls.Add(this.label1);
            this.Name = "Bai7";
            this.Text = "Bai7";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txb_input;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button bttn_find;
        private System.Windows.Forms.Button bttn_erase;
        private System.Windows.Forms.Button bttn_exit;
        private System.Windows.Forms.TextBox txb_output;
    }
}