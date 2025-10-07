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
    public partial class QHangHoa : Form
    {
       
        private XuLyHangHoa xuLyHH;
        private int a = 0;
        public QHangHoa()
        {
            InitializeComponent();
        }
        private void QHangHoa_Load(object sender, EventArgs e)
        {
            xuLyHH = new XuLyHangHoa();
            hienThidsLoaiHang(cboTenLoaiHang, xuLyHH.getDSLoaiHang());
            hienthidsKhoHang(cboTenKhoHang, xuLyHH.getDSKhoHang());
            HienThiDSHH(dgvDSHangHoa,xuLyHH.getDShangHoa());
           
        }
        private void HienThiDSHH(DataGridView dgv, List<HangHoa> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            dgv.Refresh();
        }
        private void hienThidsLoaiHang(ComboBox cb,List<LoaiHang> ds)
        {
            cb.DisplayMember = "TenLoai";
            cb.ValueMember = "MaLoai";
            cb.DataSource = ds;
        }
        private void hienthidsKhoHang(ComboBox cbo,List<KhoHang> list)
        {
            cbo.DisplayMember = "TenKho";
            cbo.ValueMember = "MaKho";
            cbo.DataSource= list;   
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnThemHH_Click(object sender, EventArgs e)
        {
            LoaiHang loai = new LoaiHang();
            loai = xuLyHH.TimLH(cboTenLoaiHang.Text);

            KhoHang kho=new KhoHang();
            kho=xuLyHH.TimKhohang(cboTenKhoHang.Text);
            HangHoa hh=new HangHoa(txtMaHang.Text,txtTenHang.Text,txtDonViTinh.Text,int.Parse(txtDonGia.Text),loai,kho);
            xuLyHH.ThemHH(hh);
            HienThiDSHH(dgvDSHangHoa, xuLyHH.getDShangHoa());
        }
        private void btnXoaHH_Click(object sender, EventArgs e)
        {
            if (xuLyHH.XoaHH(a) == true)
            {
                HienThiDSHH(dgvDSHangHoa,xuLyHH.getDShangHoa());
            }
        }
        private void btnSuaHH_Click(object sender, EventArgs e)
        {
            LoaiHang loai = new LoaiHang();
            loai = xuLyHH.TimLH(cboTenLoaiHang.Text);
            KhoHang kho = new KhoHang();
            kho = xuLyHH.TimKhohang(cboTenKhoHang.Text);
            HangHoa hangHoa = new HangHoa(txtMaHang.Text,txtTenHang.Text,txtDonViTinh.Text,int.Parse(txtDonGia.Text),loai,kho);
            if (xuLyHH.SuaHH(hangHoa, a) == true)
            {
                HienThiDSHH(dgvDSHangHoa, xuLyHH.getDShangHoa());
                MessageBox.Show("Đã cập nhật loại hàng", "Thông báo", MessageBoxButtons.OK);
            }
        }
        private HangHoa hanghoa=new HangHoa();
        private void dgvDSHangHoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                a=e.RowIndex;
                DataGridViewRow row= new DataGridViewRow();
                row=dgvDSHangHoa.Rows[a];
                string mahh=row.Cells[0].Value.ToString();
                hanghoa=xuLyHH.TimHang(mahh);
                txtMaHang.Text = hanghoa.MaHang;
                txtTenHang.Text= hanghoa.TenHang;
                txtDonViTinh.Text=hanghoa.DonViTinh;
                txtDonGia.Text=hanghoa.DonGia.ToString();
                cboTenLoaiHang.Text=hanghoa.TenLoaiHang;
            }
            catch (Exception err) { }
        }
        private void btnTimMaHH_Click(object sender, EventArgs e)
        {
            List<HangHoa> dskq=new List<HangHoa>();
            if (radTimHangTheoMa.Checked == true)
            {
                dskq = xuLyHH.TimMaHang(txtTimMaHH.Text);
                if (dskq.Count > 0)
                {
                    HienThiDSHH(dgvDSHangHoa, dskq);
                }
            }
            else if (radTimHangTheoLoai.Checked == true)
            {
                dskq = xuLyHH.TimHangTheoLoai(txtTimHangTheoLoai.Text);
                if(dskq.Count > 0)
                {
                    HienThiDSHH(dgvDSHangHoa , dskq);
                }
            }
            else if (radTimHangTheoKho.Checked == true)
            {
              
                dskq=xuLyHH.TimHangTheoKho(txtTimHangTheoKho.Text);
                if(dskq.Count > 0) 
                    HienThiDSHH(dgvDSHangHoa,dskq);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
