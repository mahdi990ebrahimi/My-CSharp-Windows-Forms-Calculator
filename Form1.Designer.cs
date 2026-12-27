namespace My_Calculator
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
            lblHistory = new Label();
            lblDisplay = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            button20 = new Button();
            button19 = new Button();
            button18 = new Button();
            button17 = new Button();
            button16 = new Button();
            button15 = new Button();
            button14 = new Button();
            button13 = new Button();
            button12 = new Button();
            button11 = new Button();
            button10 = new Button();
            button9 = new Button();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblHistory
            // 
            lblHistory.Dock = DockStyle.Top;
            lblHistory.Font = new Font("Segoe UI", 11F);
            lblHistory.ForeColor = Color.Gray;
            lblHistory.Location = new Point(10, 10);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(318, 40);
            lblHistory.TabIndex = 0;
            lblHistory.TextAlign = ContentAlignment.BottomRight;
            // 
            // lblDisplay
            // 
            lblDisplay.Dock = DockStyle.Top;
            lblDisplay.Font = new Font("Segoe UI", 28F);
            lblDisplay.ForeColor = Color.White;
            lblDisplay.Location = new Point(10, 50);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(318, 90);
            lblDisplay.TabIndex = 1;
            lblDisplay.Text = "0";
            lblDisplay.TextAlign = ContentAlignment.BottomRight;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(button20, 3, 4);
            tableLayoutPanel1.Controls.Add(button19, 2, 4);
            tableLayoutPanel1.Controls.Add(button18, 1, 4);
            tableLayoutPanel1.Controls.Add(button17, 0, 4);
            tableLayoutPanel1.Controls.Add(button16, 3, 3);
            tableLayoutPanel1.Controls.Add(button15, 2, 3);
            tableLayoutPanel1.Controls.Add(button14, 1, 3);
            tableLayoutPanel1.Controls.Add(button13, 0, 3);
            tableLayoutPanel1.Controls.Add(button12, 3, 2);
            tableLayoutPanel1.Controls.Add(button11, 2, 2);
            tableLayoutPanel1.Controls.Add(button10, 1, 2);
            tableLayoutPanel1.Controls.Add(button9, 0, 2);
            tableLayoutPanel1.Controls.Add(button8, 3, 1);
            tableLayoutPanel1.Controls.Add(button7, 2, 1);
            tableLayoutPanel1.Controls.Add(button6, 1, 1);
            tableLayoutPanel1.Controls.Add(button5, 0, 1);
            tableLayoutPanel1.Controls.Add(button4, 3, 0);
            tableLayoutPanel1.Controls.Add(button3, 2, 0);
            tableLayoutPanel1.Controls.Add(button2, 1, 0);
            tableLayoutPanel1.Controls.Add(button1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(10, 140);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(318, 354);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // button20
            // 
            button20.BackColor = Color.FromArgb(124, 198, 178);
            button20.Dock = DockStyle.Fill;
            button20.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button20.FlatAppearance.BorderSize = 0;
            button20.FlatStyle = FlatStyle.Flat;
            button20.Font = new Font("Segoe UI", 14F);
            button20.ForeColor = Color.FromArgb(27, 31, 42);
            button20.Location = new Point(240, 283);
            button20.Name = "button20";
            button20.Size = new Size(75, 68);
            button20.TabIndex = 19;
            button20.Text = "=";
            button20.UseVisualStyleBackColor = false;
            button20.Click += Button_Click;
            // 
            // button19
            // 
            button19.BackColor = Color.FromArgb(49, 57, 77);
            button19.Dock = DockStyle.Fill;
            button19.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button19.FlatAppearance.BorderSize = 0;
            button19.FlatStyle = FlatStyle.Flat;
            button19.Font = new Font("Segoe UI", 14F);
            button19.ForeColor = Color.White;
            button19.Location = new Point(161, 283);
            button19.Name = "button19";
            button19.Size = new Size(73, 68);
            button19.TabIndex = 18;
            button19.Text = ".";
            button19.UseVisualStyleBackColor = false;
            button19.Click += Button_Click;
            // 
            // button18
            // 
            button18.BackColor = Color.FromArgb(49, 57, 77);
            button18.Dock = DockStyle.Fill;
            button18.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button18.FlatAppearance.BorderSize = 0;
            button18.FlatStyle = FlatStyle.Flat;
            button18.Font = new Font("Segoe UI", 14F);
            button18.ForeColor = Color.White;
            button18.Location = new Point(82, 283);
            button18.Name = "button18";
            button18.Size = new Size(73, 68);
            button18.TabIndex = 17;
            button18.Text = "0";
            button18.UseVisualStyleBackColor = false;
            button18.Click += Button_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.FromArgb(49, 57, 77);
            button17.Dock = DockStyle.Fill;
            button17.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button17.FlatAppearance.BorderSize = 0;
            button17.FlatStyle = FlatStyle.Flat;
            button17.Font = new Font("Segoe UI", 14F);
            button17.ForeColor = Color.White;
            button17.Location = new Point(3, 283);
            button17.Name = "button17";
            button17.Size = new Size(73, 68);
            button17.TabIndex = 16;
            button17.Text = "±";
            button17.UseVisualStyleBackColor = false;
            button17.Click += Button_Click;
            // 
            // button16
            // 
            button16.BackColor = Color.FromArgb(62, 78, 110);
            button16.Dock = DockStyle.Fill;
            button16.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button16.FlatAppearance.BorderSize = 0;
            button16.FlatStyle = FlatStyle.Flat;
            button16.Font = new Font("Segoe UI", 14F);
            button16.ForeColor = Color.White;
            button16.Location = new Point(240, 213);
            button16.Name = "button16";
            button16.Size = new Size(75, 64);
            button16.TabIndex = 15;
            button16.Text = "+";
            button16.UseVisualStyleBackColor = false;
            button16.Click += Button_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.FromArgb(49, 57, 77);
            button15.Dock = DockStyle.Fill;
            button15.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button15.FlatAppearance.BorderSize = 0;
            button15.FlatStyle = FlatStyle.Flat;
            button15.Font = new Font("Segoe UI", 14F);
            button15.ForeColor = Color.White;
            button15.Location = new Point(161, 213);
            button15.Name = "button15";
            button15.Size = new Size(73, 64);
            button15.TabIndex = 14;
            button15.Text = "3";
            button15.UseVisualStyleBackColor = false;
            button15.Click += Button_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.FromArgb(49, 57, 77);
            button14.Dock = DockStyle.Fill;
            button14.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button14.FlatAppearance.BorderSize = 0;
            button14.FlatStyle = FlatStyle.Flat;
            button14.Font = new Font("Segoe UI", 14F);
            button14.ForeColor = Color.White;
            button14.Location = new Point(82, 213);
            button14.Name = "button14";
            button14.Size = new Size(73, 64);
            button14.TabIndex = 13;
            button14.Text = "2";
            button14.UseVisualStyleBackColor = false;
            button14.Click += Button_Click;
            // 
            // button13
            // 
            button13.BackColor = Color.FromArgb(49, 57, 77);
            button13.Dock = DockStyle.Fill;
            button13.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button13.FlatAppearance.BorderSize = 0;
            button13.FlatStyle = FlatStyle.Flat;
            button13.Font = new Font("Segoe UI", 14F);
            button13.ForeColor = Color.White;
            button13.Location = new Point(3, 213);
            button13.Name = "button13";
            button13.Size = new Size(73, 64);
            button13.TabIndex = 12;
            button13.Text = "1";
            button13.UseVisualStyleBackColor = false;
            button13.Click += Button_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.FromArgb(62, 78, 110);
            button12.Dock = DockStyle.Fill;
            button12.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Segoe UI", 14F);
            button12.ForeColor = Color.White;
            button12.Location = new Point(240, 143);
            button12.Name = "button12";
            button12.Size = new Size(75, 64);
            button12.TabIndex = 11;
            button12.Text = "−";
            button12.UseVisualStyleBackColor = false;
            button12.Click += Button_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.FromArgb(49, 57, 77);
            button11.Dock = DockStyle.Fill;
            button11.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button11.FlatAppearance.BorderSize = 0;
            button11.FlatStyle = FlatStyle.Flat;
            button11.Font = new Font("Segoe UI", 14F);
            button11.ForeColor = Color.White;
            button11.Location = new Point(161, 143);
            button11.Name = "button11";
            button11.Size = new Size(73, 64);
            button11.TabIndex = 10;
            button11.Text = "6";
            button11.UseVisualStyleBackColor = false;
            button11.Click += Button_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(49, 57, 77);
            button10.Dock = DockStyle.Fill;
            button10.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI", 14F);
            button10.ForeColor = Color.White;
            button10.Location = new Point(82, 143);
            button10.Name = "button10";
            button10.Size = new Size(73, 64);
            button10.TabIndex = 9;
            button10.Text = "5";
            button10.UseVisualStyleBackColor = false;
            button10.Click += Button_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(49, 57, 77);
            button9.Dock = DockStyle.Fill;
            button9.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI", 14F);
            button9.ForeColor = Color.White;
            button9.Location = new Point(3, 143);
            button9.Name = "button9";
            button9.Size = new Size(73, 64);
            button9.TabIndex = 8;
            button9.Text = "4";
            button9.UseVisualStyleBackColor = false;
            button9.Click += Button_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(62, 78, 110);
            button8.Dock = DockStyle.Fill;
            button8.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI", 14F);
            button8.ForeColor = Color.White;
            button8.Location = new Point(240, 73);
            button8.Name = "button8";
            button8.Size = new Size(75, 64);
            button8.TabIndex = 7;
            button8.Text = "×";
            button8.UseVisualStyleBackColor = false;
            button8.Click += Button_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(49, 57, 77);
            button7.Dock = DockStyle.Fill;
            button7.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 14F);
            button7.ForeColor = Color.White;
            button7.Location = new Point(161, 73);
            button7.Name = "button7";
            button7.Size = new Size(73, 64);
            button7.TabIndex = 6;
            button7.Text = "9";
            button7.UseVisualStyleBackColor = false;
            button7.Click += Button_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(49, 57, 77);
            button6.Dock = DockStyle.Fill;
            button6.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 14F);
            button6.ForeColor = Color.White;
            button6.Location = new Point(82, 73);
            button6.Name = "button6";
            button6.Size = new Size(73, 64);
            button6.TabIndex = 5;
            button6.Text = "8";
            button6.UseVisualStyleBackColor = false;
            button6.Click += Button_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(49, 57, 77);
            button5.Dock = DockStyle.Fill;
            button5.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 14F);
            button5.ForeColor = Color.White;
            button5.Location = new Point(3, 73);
            button5.Name = "button5";
            button5.Size = new Size(73, 64);
            button5.TabIndex = 4;
            button5.Text = "7";
            button5.UseVisualStyleBackColor = false;
            button5.Click += Button_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(62, 78, 110);
            button4.Dock = DockStyle.Fill;
            button4.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 14F);
            button4.ForeColor = Color.White;
            button4.Location = new Point(240, 3);
            button4.Name = "button4";
            button4.Size = new Size(75, 64);
            button4.TabIndex = 3;
            button4.Text = "÷";
            button4.UseVisualStyleBackColor = false;
            button4.Click += Button_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(49, 57, 77);
            button3.Dock = DockStyle.Fill;
            button3.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 14F);
            button3.ForeColor = Color.White;
            button3.Location = new Point(161, 3);
            button3.Name = "button3";
            button3.Size = new Size(73, 64);
            button3.TabIndex = 2;
            button3.Text = "⌫";
            button3.UseVisualStyleBackColor = false;
            button3.Click += Button_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(49, 57, 77);
            button2.Dock = DockStyle.Fill;
            button2.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 14F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(82, 3);
            button2.Name = "button2";
            button2.Size = new Size(73, 64);
            button2.TabIndex = 1;
            button2.Text = "CE";
            button2.UseVisualStyleBackColor = false;
            button2.Click += Button_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(49, 57, 77);
            button1.Dock = DockStyle.Fill;
            button1.FlatAppearance.BorderColor = Color.FromArgb(49, 57, 77);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 14F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(73, 64);
            button1.TabIndex = 0;
            button1.Text = "C";
            button1.UseVisualStyleBackColor = false;
            button1.Click += Button_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(27, 31, 42);
            ClientSize = new Size(338, 504);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(lblDisplay);
            Controls.Add(lblHistory);
            Name = "Form1";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHistory;
        private Label lblDisplay;
        private TableLayoutPanel tableLayoutPanel1;
        private Button button20;
        private Button button19;
        private Button button18;
        private Button button17;
        private Button button16;
        private Button button15;
        private Button button14;
        private Button button13;
        private Button button12;
        private Button button11;
        private Button button10;
        private Button button9;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
    }
}
