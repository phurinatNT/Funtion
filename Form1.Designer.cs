namespace Funtion104
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox5 = new TextBox();
            label9 = new Label();
            label10 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 255, 192);
            button1.ForeColor = Color.DarkBlue;
            button1.Location = new Point(235, 239);
            button1.Name = "button1";
            button1.Size = new Size(148, 38);
            button1.TabIndex = 0;
            button1.Text = "สมัครสมาชิก";
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(141, 40);
            label1.Name = "label1";
            label1.Size = new Size(20, 15);
            label1.TabIndex = 1;
            label1.Text = "ชื่อ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(99, 120);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "ชื่อบัญชีผู้ใช้";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(117, 163);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 3;
            label3.Text = "รหัสผ่าน";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(92, 202);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 4;
            label4.Text = "ยืนยันรหัสผ่าน";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(167, 37);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(282, 23);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(167, 117);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(282, 23);
            textBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(167, 160);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(282, 23);
            textBox3.TabIndex = 7;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(167, 199);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(282, 23);
            textBox4.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(455, 40);
            label5.Name = "label5";
            label5.Size = new Size(113, 15);
            label5.TabIndex = 9;
            label5.Text = "ต้องไม่ต่ำกว่า 4 ตัวอักษร";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(455, 120);
            label6.Name = "label6";
            label6.Size = new Size(107, 15);
            label6.TabIndex = 10;
            label6.Text = "ต้องไม่เกิน 20 ตัวอักษร";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(455, 163);
            label7.Name = "label7";
            label7.Size = new Size(97, 15);
            label7.TabIndex = 11;
            label7.Text = "ไม่ต่ำกว่า 8 ตัวอักษร";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(455, 202);
            label8.Name = "label8";
            label8.Size = new Size(93, 15);
            label8.TabIndex = 12;
            label8.Text = "รหัสผ่านต้องตรงกัน";
            label8.Click += label8_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(167, 77);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(282, 23);
            textBox5.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(117, 80);
            label9.Name = "label9";
            label9.Size = new Size(45, 15);
            label9.TabIndex = 14;
            label9.Text = "นามสกุล";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(455, 80);
            label10.Name = "label10";
            label10.Size = new Size(113, 15);
            label10.TabIndex = 15;
            label10.Text = "ต้องไม่ต่ำกว่า 4 ตัวอักษร";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(textBox5);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox5;
        private Label label9;
        private Label label10;
    }
}
