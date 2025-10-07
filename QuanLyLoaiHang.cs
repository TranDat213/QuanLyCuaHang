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
    public partial class QuanLyLoaiHang : Form
    {
        private XuLyLoaiHang xuLyLoai;
        private int vtriht = 0;
        private LoaiHang loaiHang=new LoaiHang();
        public QuanLyLoaiHang()
        {
            InitializeComponent();
            xuLyLoai = new XuLyLoaiHang();
        }
        private void HienThiDSLoaiHang(DataGridView dgv,List<LoaiHang> dss) {
            dgv.DataSource = null;
            dgv.DataSource = dss;
            dgv.Refresh();
        }
        private void QuanLyLoaiHang_Load(object sender, EventArgs e)
        {
            HienThiDSLoaiHang(dgvLoaiHang, xuLyLoai.getDSLoaiHang());
        }
        private void btnThemLoaiHang_Click(object sender, EventArgs e)
        {
            
            LoaiHang loai=new LoaiHang(txtMaLoai.Text,txtTenLoai.Text);
            xuLyLoai.ThemLoai(loai);
            HienThiDSLoaiHang(dgvLoaiHang,xuLyLoai.getDSLoaiHang());
        }
        private void btnXoaLoaiHang_Click(object sender, EventArgs e)
        {
            if (xuLyLoai.XoaLoaiHang(vtriht))
            {
                HienThiDSLoaiHang(dgvLoaiHang, xuLyLoai.getDSLoaiHang());
            }
        }
        private void btnSuaLoaiHang_Click(object sender, EventArgs e)
        {
            LoaiHang loaii = new LoaiHang(txtMaLoai.Text, txtTenLoai.Text);
            if (xuLyLoai.SuaLoaiHang(vtriht, loaii) == true)
            {
                MessageBox.Show("Đã cập nhật loại hàng", "Thông báo", MessageBoxButtons.OK);
                HienThiDSLoaiHang(dgvLoaiHang, xuLyLoai.getDSLoaiHang());
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dgvLoaiHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try { 
                vtriht=e.RowIndex;
                DataGridViewRow row=new DataGridViewRow();
                row=dgvLoaiHang.Rows[vtriht];
                string maloai=row.Cells[0].Value.ToString();
                loaiHang = xuLyLoai.TimLoaiHang(maloai);
                txtMaLoai.Text=loaiHang.MaLoai;
                txtTenLoai.Text=loaiHang.TenLoai;
            }
            catch(Exception err) { }
        }
    }
}
