using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDonDatHangOnline
{
   
    public partial class FormKho : Form
    {
        private KhoHang cua=new KhoHang();
        private DanhMucKho dmKho;
        private int vtrii = 0;
        public FormKho()
        {
            InitializeComponent();
            dmKho = new DanhMucKho();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maKho = txtMaKho.Text;
            string tenKho = txtTenKho.Text;
            string diaChi = txtDiaChiKho.Text;

            KhoHang kho = new KhoHang(maKho, tenKho, diaChi);
            dmKho.ThemKho(kho);

            HienThiDanhSachKho(dgvKhoHang, dmKho.getDSCuaHang());
        }
        private void HienThiDanhSachKho(DataGridView dgv,List<KhoHang> d)
        {
            dgv.DataSource = null;
            dgv.DataSource = d;
            dgv.Refresh();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
                this.Close();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
                if (dmKho.XoaKho(vtrii))
                    HienThiDanhSachKho(dgvKhoHang, dmKho.getDSCuaHang());
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            string maKho=txtMaKho.Text;
            string tenKho=txtTenKho.Text;
            string dc=txtDiaChiKho.Text;

            KhoHang khoHang=new KhoHang(maKho,tenKho,dc);
            if (dmKho.Sua(khoHang, vtrii))
            {
                MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK);
                HienThiDanhSachKho(dgvKhoHang, dmKho.getDSCuaHang());
            }
        }
        private void dgvKhoHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                vtrii = e.RowIndex;
                DataGridViewRow row = new DataGridViewRow();
                row = dgvKhoHang.Rows[vtrii];
                string macuahang = row.Cells[0].Value.ToString();
                cua = dmKho.TimKhoHang(macuahang);

                txtMaKho.Text = cua.MaKho;
                txtTenKho.Text = cua.TenKho;
                txtDiaChiKho.Text = cua.DiaChiKho;
            }
            catch(Exception err) { }
        }
        private void FormKho_Load(object sender, EventArgs e)
        {
            HienThiDanhSachKho(dgvKhoHang, dmKho.getDSCuaHang());
            
        }
        private void btnTimMaCuaHang_Click(object sender, EventArgs e)
        {
            List<KhoHang> dskhoHangs = new List<KhoHang>();
            dskhoHangs = dmKho.TimMaCuaHang(txtTimMaCuaHang.Text);
            if (dskhoHangs.Count > 0)
            {
                HienThiDanhSachKho(dgvKhoHang, dskhoHangs);
            }
        }
    }
}
