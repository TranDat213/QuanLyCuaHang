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
    
    public partial class fQLNhanVien : Form
    {
        private XuLyNhanVien xlNV;
        public fQLNhanVien()
        {
            InitializeComponent();
            xlNV = new XuLyNhanVien();
        }
        private void fQLNhanVien_Load(object sender, EventArgs e)
        {
            HTDSNV(dgvNhanVien, xlNV.getdsNhanVien());
        }
        private void HTDSNV(DataGridView dgv,List<NhanVien> list)
        {
            dgv.DataSource = null;
            dgv.DataSource=list;
            dgv.Refresh();
        }
        private void btnThemNV_Click(object sender, EventArgs e)
        {
            if (txtDienThoai.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là 10 số", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtCCCD.Text.Length != 12)
            {
                MessageBox.Show("Số cccd phải là 12 số", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                NhanVien nhanVien = new NhanVien(txtMaNV.Text, txtTenNV.Text, txtDienThoai.Text, txtDiaChiNV.Text, txtCCCD.Text, dtbNgayBDLam.Value);
           
                xlNV.ThemNV(nhanVien);
            
         
                HTDSNV(dgvNhanVien, xlNV.getdsNhanVien());
            }
        }
        private int locate = 0;
        private void btnSuaNV_Click(object sender, EventArgs e)
        {
            NhanVien nhanVien = new NhanVien(txtMaNV.Text, txtTenNV.Text, txtDienThoai.Text, txtDiaChiNV.Text, txtCCCD.Text, dtbNgayBDLam.Value);
            if (xlNV.SuaNV(locate, nhanVien))
            {
                MessageBox.Show("Đã cập nhật nhân viên", "Thông báo", MessageBoxButtons.OK);
                HTDSNV(dgvNhanVien, xlNV.getdsNhanVien());
            }
        }
        private void btnXoaNV_Click(object sender, EventArgs e)
        {
           
            if (xlNV.XoaNV(locate))
            {
                HTDSNV(dgvNhanVien, xlNV.getdsNhanVien());
            }
        }
        private NhanVien n=new NhanVien();
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            locate = e.RowIndex;
            DataGridViewRow row = new DataGridViewRow();
            row=dgvNhanVien.Rows[locate];
            string manv=row.Cells[0].Value.ToString();
            n=xlNV.TimMa(manv);

            txtMaNV.Text = n.MaNV;
            txtTenNV.Text = n.TenNV;
            txtDienThoai.Text = n.DienThoai;
            txtDiaChiNV.Text = n.DiaChiNV;
            txtCCCD.Text=n.CCCD;
            dtbNgayBDLam.Value= n.NgayBDLam;
        }
        private void btnTimMaNV_Click(object sender, EventArgs e)
        {
            List<NhanVien> nhanViens = new List<NhanVien>();
            nhanViens = xlNV.TimMaNV(txtTimNV.Text);
            if (nhanViens.Count > 0)
            {
                HTDSNV(dgvNhanVien, nhanViens);
            }
            else
            {
                MessageBox.Show("Khong tim thay nv", "THong bao", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
           this.Close();
        }      
    }
}
