namespace Winform.Array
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
            label1 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            lblCount = new Label();
            lblSum = new Label();
            lblAverage = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 37);
            label1.Name = "label1";
            label1.Size = new Size(148, 28);
            label1.TabIndex = 0;
            label1.Text = "กรอกข้อมูลตัวเลข";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(57, 88);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(292, 479);
            textBox1.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(380, 93);
            button1.Name = "button1";
            button1.Size = new Size(155, 89);
            button1.TabIndex = 2;
            button1.Text = "ประมวลผล";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 20F);
            lblCount.Location = new Point(567, 93);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(183, 46);
            lblCount.TabIndex = 3;
            lblCount.Text = "จำนวนข้อมูล";
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.Font = new Font("Segoe UI", 20F);
            lblSum.Location = new Point(643, 153);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(107, 46);
            lblSum.TabIndex = 4;
            lblSum.Text = "ผลรวม";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Font = new Font("Segoe UI", 20F);
            lblAverage.Location = new Point(629, 214);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(121, 46);
            lblAverage.TabIndex = 5;
            lblAverage.Text = "ค่าเฉลี่ย";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(643, 278);
            label2.Name = "label2";
            label2.Size = new Size(124, 46);
            label2.TabIndex = 4;
            label2.Text = "ค่าสูงสุด";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(629, 339);
            label3.Name = "label3";
            label3.Size = new Size(128, 46);
            label3.TabIndex = 5;
            label3.Text = "ค่าต่ำสุด";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(1100, 630);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblAverage);
            Controls.Add(lblSum);
            Controls.Add(lblCount);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "ทดสอบการใช้งาน Array";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button button1;
        private Label lblCount;
        private Label lblSum;
        private Label lblAverage;
        private Label label2;
        private Label label3;
    }
}
