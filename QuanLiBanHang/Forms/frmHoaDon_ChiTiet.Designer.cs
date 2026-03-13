namespace QuanLiBanHang.Forms
{
    partial class frmHoaDon_ChiTiet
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
            grboxTTHD = new GroupBox();
            txtGhiChu = new TextBox();
            label5 = new Label();
            cboKhachHang = new ComboBox();
            cboNhanVien = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            btnThoat = new Button();
            btnXoa = new Button();
            btnXacNhanBan = new Button();
            btnInHoaDon = new Button();
            groupBox1 = new GroupBox();
            label6 = new Label();
            numDonGiaBan = new NumericUpDown();
            numSoLuongBan = new NumericUpDown();
            cboSanPham = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            SanPhamID = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            SoLuongBan = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            btnLuuHoaDon = new Button();
            grboxTTHD.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // grboxTTHD
            // 
            grboxTTHD.Controls.Add(txtGhiChu);
            grboxTTHD.Controls.Add(label5);
            grboxTTHD.Controls.Add(cboKhachHang);
            grboxTTHD.Controls.Add(cboNhanVien);
            grboxTTHD.Controls.Add(label2);
            grboxTTHD.Controls.Add(label1);
            grboxTTHD.Location = new Point(7, 3);
            grboxTTHD.Name = "grboxTTHD";
            grboxTTHD.Size = new Size(660, 115);
            grboxTTHD.TabIndex = 8;
            grboxTTHD.TabStop = false;
            grboxTTHD.Text = "Thông tin hóa đơn";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(116, 69);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(538, 23);
            txtGhiChu.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(311, 31);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 4;
            label5.Text = "Khách Hàng: ";
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(393, 28);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(249, 23);
            cboKhachHang.TabIndex = 3;
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(104, 29);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(201, 23);
            cboNhanVien.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 69);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 1;
            label2.Text = "Ghi chú hóa đơn: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 31);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 0;
            label1.Text = "Nhân viên lập: ";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(422, 415);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 14;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(568, 61);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 13;
            btnXoa.Text = "Xóa ";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhanBan
            // 
            btnXacNhanBan.Location = new Point(454, 61);
            btnXacNhanBan.Name = "btnXacNhanBan";
            btnXacNhanBan.Size = new Size(108, 23);
            btnXacNhanBan.TabIndex = 16;
            btnXacNhanBan.Text = "Xác nhận bán";
            btnXacNhanBan.UseVisualStyleBackColor = true;
            btnXacNhanBan.Click += btnXacNhanBan_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Location = new Point(329, 415);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(75, 23);
            btnInHoaDon.TabIndex = 15;
            btnInHoaDon.Text = "In Hóa Đơn";
            btnInHoaDon.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(numDonGiaBan);
            groupBox1.Controls.Add(numSoLuongBan);
            groupBox1.Controls.Add(btnXacNhanBan);
            groupBox1.Controls.Add(cboSanPham);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(7, 124);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(660, 115);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin chi tiết hóa đơn";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(326, 31);
            label6.Name = "label6";
            label6.Size = new Size(72, 15);
            label6.TabIndex = 17;
            label6.Text = "Đơn Giá Bán";
            // 
            // numDonGiaBan
            // 
            numDonGiaBan.Location = new Point(328, 61);
            numDonGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGiaBan.Name = "numDonGiaBan";
            numDonGiaBan.Size = new Size(120, 23);
            numDonGiaBan.TabIndex = 4;
            numDonGiaBan.ThousandsSeparator = true;
            // 
            // numSoLuongBan
            // 
            numSoLuongBan.Location = new Point(199, 59);
            numSoLuongBan.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuongBan.Name = "numSoLuongBan";
            numSoLuongBan.Size = new Size(120, 23);
            numSoLuongBan.TabIndex = 3;
            numSoLuongBan.ThousandsSeparator = true;
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(22, 58);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(171, 23);
            cboSanPham.TabIndex = 2;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(198, 31);
            label3.Name = "label3";
            label3.Size = new Size(83, 15);
            label3.TabIndex = 1;
            label3.Text = "Số Lượng Bán ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 31);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 0;
            label4.Text = "Sản Phẩm";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { SanPhamID, TenSanPham, DonGiaBan, SoLuongBan, ThanhTien });
            dataGridView1.Location = new Point(10, 243);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(657, 150);
            dataGridView1.TabIndex = 17;
            // 
            // SanPhamID
            // 
            SanPhamID.DataPropertyName = "SanPhamID";
            SanPhamID.HeaderText = "ID";
            SanPhamID.Name = "SanPhamID";
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên Sản Phẩm";
            TenSanPham.Name = "TenSanPham";
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            DonGiaBan.HeaderText = "Đơn Giá Bán";
            DonGiaBan.Name = "DonGiaBan";
            // 
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            SoLuongBan.HeaderText = "Số Lượng Bán";
            SoLuongBan.Name = "SoLuongBan";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Thành Tiền";
            ThanhTien.Name = "ThanhTien";
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.Location = new Point(220, 415);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(92, 23);
            btnLuuHoaDon.TabIndex = 18;
            btnLuuHoaDon.Text = "Lưu Hóa Đơn";
            btnLuuHoaDon.UseVisualStyleBackColor = true;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(674, 450);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(grboxTTHD);
            Controls.Add(btnInHoaDon);
            Controls.Add(btnThoat);
            Name = "frmHoaDon_ChiTiet";
            Text = "HoaDon_ChiTiet";
            Load += frmHoaDon_ChiTiet_Load;
            grboxTTHD.ResumeLayout(false);
            grboxTTHD.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grboxTTHD;
        private Button btnThoat;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLapHoaDon;
        private Button btnXacNhanBan;
        private Label label2;
        private Label label1;
        private Button btnInHoaDon;
        private GroupBox groupBox1;
        private Label label3;
        private Label label4;
        private TextBox txtGhiChu;
        private Label label5;
        private ComboBox cboKhachHang;
        private ComboBox cboNhanVien;
        private Label label6;
        private NumericUpDown numDonGiaBan;
        private NumericUpDown numSoLuongBan;
        private ComboBox cboSanPham;
        private DataGridView dataGridView1;
        private Button btnLuuHoaDon;
        private DataGridViewTextBoxColumn SanPhamID;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}