namespace QuanLiBanHang.Forms
{
    partial class frmDangNhap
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
            labDangNhap = new Label();
            labTenDangNhap = new Label();
            labMatKhau = new Label();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            btnDangNhap = new Button();
            btnHuyBo = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labDangNhap
            // 
            labDangNhap.AutoSize = true;
            labDangNhap.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labDangNhap.Location = new Point(530, 50);
            labDangNhap.Name = "labDangNhap";
            labDangNhap.Size = new Size(165, 32);
            labDangNhap.TabIndex = 0;
            labDangNhap.Text = "ĐĂNG NHẬP";
            // 
            // labTenDangNhap
            // 
            labTenDangNhap.AutoSize = true;
            labTenDangNhap.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labTenDangNhap.Location = new Point(406, 119);
            labTenDangNhap.Name = "labTenDangNhap";
            labTenDangNhap.Size = new Size(164, 28);
            labTenDangNhap.TabIndex = 1;
            labTenDangNhap.Text = "Tên Đăng Nhập: ";
            // 
            // labMatKhau
            // 
            labMatKhau.AutoSize = true;
            labMatKhau.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labMatKhau.Location = new Point(406, 225);
            labMatKhau.Name = "labMatKhau";
            labMatKhau.Size = new Size(110, 28);
            labMatKhau.TabIndex = 2;
            labMatKhau.Text = "Mật Khẩu: ";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(446, 168);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(320, 31);
            txtTenDangNhap.TabIndex = 3;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(446, 273);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '.';
            txtMatKhau.Size = new Size(320, 31);
            txtMatKhau.TabIndex = 4;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.Location = new Point(446, 336);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(131, 34);
            btnDangNhap.TabIndex = 5;
            btnDangNhap.Text = "Đăng Nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuyBo.Location = new Point(635, 336);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(131, 34);
            btnHuyBo.TabIndex = 6;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.log_in;
            pictureBox1.Location = new Point(78, 119);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(232, 251);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btnHuyBo);
            Controls.Add(btnDangNhap);
            Controls.Add(txtMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(labMatKhau);
            Controls.Add(labTenDangNhap);
            Controls.Add(labDangNhap);
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng Nhập";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labDangNhap;
        private Label labTenDangNhap;
        private Label labMatKhau;
        public TextBox txtTenDangNhap;
        public TextBox txtMatKhau;
        private Button btnDangNhap;
        private Button btnHuyBo;
        private PictureBox pictureBox1;
    }
}