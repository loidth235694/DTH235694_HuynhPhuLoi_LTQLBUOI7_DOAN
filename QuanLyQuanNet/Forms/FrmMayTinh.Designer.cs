namespace QuanLyQuanNet.Forms
{
    partial class FrmMayTinh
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
            panelMain = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label6 = new Label();
            comboBox3 = new ComboBox();
            comboBox4 = new ComboBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label4 = new Label();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvMayTinh = new DataGridView();
            panelMenu = new Panel();
            btnTaiKhoan = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panelTop = new Panel();
            lblWelcome = new Label();
            btnDangXuat = new Button();
            panel2 = new Panel();
            label5 = new Label();
            panelMain.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMayTinh).BeginInit();
            panelMenu.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(tableLayoutPanel1);
            panelMain.Controls.Add(panelMenu);
            panelMain.Controls.Add(panelTop);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1196, 592);
            panelMain.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 74.47595F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.524044F));
            tableLayoutPanel1.Controls.Add(groupBox1, 1, 0);
            tableLayoutPanel1.Controls.Add(dgvMayTinh, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(130, 45);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1066, 547);
            tableLayoutPanel1.TabIndex = 9;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.MenuHighlight;
            groupBox1.Location = new Point(796, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(267, 519);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin máy";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(comboBox3);
            groupBox2.Controls.Add(comboBox4);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = SystemColors.MenuHighlight;
            groupBox2.Location = new Point(3, 222);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(261, 294);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin máy";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(5, 185);
            label6.Name = "label6";
            label6.Size = new Size(69, 17);
            label6.TabIndex = 13;
            label6.Text = "Trạng thái:";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(80, 182);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(153, 25);
            comboBox3.TabIndex = 12;
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Location = new Point(80, 133);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(153, 25);
            comboBox4.TabIndex = 11;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(80, 88);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(153, 25);
            textBox3.TabIndex = 10;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(81, 44);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(153, 25);
            textBox4.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(5, 136);
            label7.Name = "label7";
            label7.Size = new Size(57, 17);
            label7.TabIndex = 8;
            label7.Text = "Khu vực:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(5, 91);
            label8.Name = "label8";
            label8.Size = new Size(59, 17);
            label8.TabIndex = 7;
            label8.Text = "Tên máy:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(6, 47);
            label9.Name = "label9";
            label9.Size = new Size(58, 17);
            label9.TabIndex = 6;
            label9.Text = "Mã máy:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(5, 185);
            label4.Name = "label4";
            label4.Size = new Size(69, 17);
            label4.TabIndex = 13;
            label4.Text = "Trạng thái:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(80, 182);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(153, 25);
            comboBox2.TabIndex = 12;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(80, 133);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(153, 25);
            comboBox1.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(80, 88);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(153, 25);
            textBox2.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(81, 44);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(153, 25);
            textBox1.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(5, 136);
            label3.Name = "label3";
            label3.Size = new Size(57, 17);
            label3.TabIndex = 8;
            label3.Text = "Khu vực:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(5, 91);
            label2.Name = "label2";
            label2.Size = new Size(59, 17);
            label2.TabIndex = 7;
            label2.Text = "Tên máy:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(6, 47);
            label1.Name = "label1";
            label1.Size = new Size(58, 17);
            label1.TabIndex = 6;
            label1.Text = "Mã máy:";
            // 
            // dgvMayTinh
            // 
            dgvMayTinh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMayTinh.Dock = DockStyle.Fill;
            dgvMayTinh.Location = new Point(3, 3);
            dgvMayTinh.Name = "dgvMayTinh";
            dgvMayTinh.Size = new Size(787, 541);
            dgvMayTinh.TabIndex = 0;
            dgvMayTinh.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(35, 69, 133);
            panelMenu.Controls.Add(btnTaiKhoan);
            panelMenu.Controls.Add(button5);
            panelMenu.Controls.Add(button4);
            panelMenu.Controls.Add(button3);
            panelMenu.Controls.Add(button2);
            panelMenu.Controls.Add(button1);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 45);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(130, 547);
            panelMenu.TabIndex = 8;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackColor = Color.FromArgb(31, 58, 110);
            btnTaiKhoan.FlatStyle = FlatStyle.Popup;
            btnTaiKhoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Location = new Point(12, 300);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(107, 35);
            btnTaiKhoan.TabIndex = 13;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(31, 58, 110);
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(12, 242);
            button5.Name = "button5";
            button5.Size = new Size(107, 35);
            button5.TabIndex = 12;
            button5.Text = "Hoá đơn";
            button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(31, 58, 110);
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(12, 132);
            button4.Name = "button4";
            button4.Size = new Size(107, 35);
            button4.TabIndex = 11;
            button4.Text = "Phiên chơi";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(31, 58, 110);
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(12, 186);
            button3.Name = "button3";
            button3.Size = new Size(107, 35);
            button3.TabIndex = 10;
            button3.Text = "Khách hàng";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(31, 58, 110);
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(12, 80);
            button2.Name = "button2";
            button2.Size = new Size(107, 35);
            button2.TabIndex = 9;
            button2.Text = "Khu vực";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(31, 58, 110);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(12, 25);
            button1.Name = "button1";
            button1.Size = new Size(107, 35);
            button1.TabIndex = 8;
            button1.Text = "Máy tính";
            button1.UseVisualStyleBackColor = false;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(46, 94, 170);
            panelTop.Controls.Add(lblWelcome);
            panelTop.Controls.Add(btnDangXuat);
            panelTop.Controls.Add(panel2);
            panelTop.Controls.Add(label5);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1196, 45);
            panelTop.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = SystemColors.ButtonHighlight;
            lblWelcome.Location = new Point(292, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(342, 25);
            lblWelcome.TabIndex = 8;
            lblWelcome.Text = "CHÀO MỪNG BẠN ĐÃ TRỞ LẠI (TÊN)";
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(218, 218, 217);
            btnDangXuat.FlatStyle = FlatStyle.Popup;
            btnDangXuat.Location = new Point(840, 8);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(89, 31);
            btnDangXuat.TabIndex = 14;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 192, 192);
            panel2.Location = new Point(142, 51);
            panel2.Name = "panel2";
            panel2.Size = new Size(704, 68);
            panel2.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(170, 25);
            label5.TabIndex = 0;
            label5.Text = "CYBER MANAGER";
            // 
            // FrmMayTinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1196, 592);
            Controls.Add(panelMain);
            Name = "FrmMayTinh";
            Text = "QuanLyMayTinh";
            Load += FrmMayTinh_Load;
            panelMain.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMayTinh).EndInit();
            panelMenu.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelTop;
        private Label label5;
        private Panel panel2;
        private Label lblWelcome;
        private Button btnDangXuat;
        private Panel panelMenu;
        private Button btnTaiKhoan;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox groupBox1;
        private Label label4;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvMayTinh;
        private GroupBox groupBox2;
        private Label label6;
        private ComboBox comboBox3;
        private ComboBox comboBox4;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label7;
        private Label label8;
        private Label label9;
    }
}