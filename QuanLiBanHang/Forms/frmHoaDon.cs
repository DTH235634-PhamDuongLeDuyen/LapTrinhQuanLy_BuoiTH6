using QuanLiBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLiBanHang.Forms
{
    public partial class frmHoaDon : Form
    {

        QLBHDbContext context = new QLBHDbContext();
        int id;
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataViewDSHD.AutoGenerateColumns = false;

            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                XemChiTiet = "Xem Chi Tiết"
            }).ToList();
            dataViewDSHD.DataSource = hd;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chitiet = new frmHoaDon_ChiTiet())
            {
                chitiet.ShowDialog();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataViewDSHD.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chitiet = new frmHoaDon_ChiTiet(id))
            {
                chitiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataViewDSHD.CurrentRow == null) return;

            string ten = dataViewDSHD.CurrentRow.Cells["HoVaTenKhachHang"].Value.ToString();

            if (MessageBox.Show("Xác nhận xóa hóa đơn của " + ten + " ?", "Xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataViewDSHD.CurrentRow.Cells["ID"].Value);

                HoaDon hd = context.HoaDon.Find(id);

                if (hd != null)
                {
                    context.HoaDon.Remove(hd);
                    context.SaveChanges();
                }

                frmHoaDon_Load(sender, e);

            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
           
        
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
           
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {

        }
    }
}
