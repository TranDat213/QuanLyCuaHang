using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDonDatHangOnline
{
    public partial class fQHoaDon : Form
    {
        private XuLyHoaDon xlHoaDon;
        private HoaDon hdChinh;
        public fQHoaDon()
        {
            InitializeComponent();
            xlHoaDon = new XuLyHoaDon();
        }
        private void fQHoaDon_Load(object sender, EventArgs e)
        {
           
            HienThiDanhSachHoaDon(dgvDSHoaDon, xlHoaDon.getDSHoaDon());
            HienThiDsNhanVien(cboTenNhanVien, xlHoaDon.getDSNhanVien());
        }
        private void HienThiDanhSachHoaDon(DataGridView dgv,List<HoaDon> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;

            dgv.Refresh();
        }
        private void btnChonHang_Click(object sender, EventArgs e)
        {
            formChiTietHoaDon f=new formChiTietHoaDon();
            if (f.ShowDialog() == DialogResult.OK)
            {
                if (hdChinh == null)
                {
                    hdChinh = new HoaDon();
                }
                hdChinh.ChiTietHD = f.DanhSachChiTietHoaDonTam;
                MessageBox.Show("Đã chọn hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnLapHD_Click(object sender, EventArgs e)
        {
            try {
                NhanVien n=new NhanVien();
                n = xlHoaDon.TimNV(cboTenNhanVien.Text);
                HoaDon hd=new HoaDon(txtMaHoaDon.Text,dtpNgayTao.Value,n,xlHoaDon.getDSChiTietHoaDon(hdChinh));
                xlHoaDon.ThemHD(hd);
                HienThiDanhSachHoaDon(dgvDSHoaDon, xlHoaDon.getDSHoaDon());
            }
            catch(Exception err)
            {
                MessageBox.Show("Vui lòng chọn hangf trước khi lập phiếu", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnXemHoaDon_Click(object sender, EventArgs e)
        {
            try 
            {
                if (dgvDSHoaDon.SelectedRows.Count == 0)
                {
                    throw new Exception("Vui lòng chọn một hóa đơn trong danh sách để xem.");
                }

                var selectedRow=dgvDSHoaDon.SelectedRows[0];
                HoaDon hd=selectedRow.DataBoundItem as HoaDon;
                if(hd != null)
                {
                    XemHoaDon xemhd = new XemHoaDon();
                    xemhd.HienThiThonhTinHoaDon(hd.MaHoaDon, hd.NgayTao, hd.TenNhanVien);
                    xemhd.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Không thể lấy thông tin từ hóa đơn đã chọn", "Thông báo", MessageBoxButtons.OK);
                }
            }
            catch(Exception err) { }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            FormDangNhap f = new FormDangNhap();
            f.ResetMatKhau();
            f.ShowDialog();
        }
        private int vitri = 0;
        private HoaDon hd=new HoaDon();
        private void dgvDSHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                vitri = e.RowIndex;
                DataGridViewRow r = new DataGridViewRow();
                r = dgvDSHoaDon.Rows[vitri];
                string ma = r.Cells[0].Value.ToString();
                hd = xlHoaDon.TimHoaDon(ma);
                txtMaHoaDon.Text = hd.MaHoaDon;
                dtpNgayTao.Value = hd.NgayTao;
                cboTenNhanVien.Text = hd.TenNhanVien;
            }
            catch( Exception err ) { } 
        }
       private void HienThiDsNhanVien(ComboBox cbo,List<NhanVien> list)
        {
            cbo.DisplayMember = "TenNV";
            cbo.ValueMember = "MaNV";
            cbo.DataSource = list;
       }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool luu = TruyCapDuLieu.ghiFile("FileOrders.dat");
            if (luu == true)
            {
                MessageBox.Show("Đã lưu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Lỗi khi lưu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        private void btnXoaHD_Click(object sender, EventArgs e)
        {
            if (xlHoaDon.XoaHD(vitri))
            {
                HienThiDanhSachHoaDon(dgvDSHoaDon, xlHoaDon.getDSHoaDon());
            }
        }
    }
}
