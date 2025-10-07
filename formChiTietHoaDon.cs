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
    public partial class formChiTietHoaDon : Form
    {
        private XuLyLoaiHang xlLoaiH;
        private XuLyHoaDon xlHoaDon;
        private XuLyHangHoa xlHang;
        private HoaDon hdtam;
        internal List<ChiTietHoaDon> DanhSachChiTietHoaDonTam { get; private set; } = new List<ChiTietHoaDon>();
        public formChiTietHoaDon()
        {
            InitializeComponent();
            xlHoaDon=new XuLyHoaDon();
            hdtam=new HoaDon();
        }
        private void formChiTietHoaDon_Load(object sender, EventArgs e)
        {
            xlLoaiH=new XuLyLoaiHang();
            xlHang=new XuLyHangHoa();
            xlHoaDon = new XuLyHoaDon();
            HienThiLoaiHang(cboLoaiHang, xlLoaiH.getDSLoaiHang());
            HienThiDSChiTietHang(dgvChiTietHoaDon, xlHang.getDShangHoa());
        }
        private void HienThiLoaiHang(ComboBox cbo, List<LoaiHang> loaiHangs)
        {
            cbo.DisplayMember = "TenLoai";
            cbo.ValueMember = "MaLoai";
            cbo.DataSource = loaiHangs;
        }
        private void HienThiDSChiTietHang(DataGridView dgv,List<HangHoa> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;
            dgv.Refresh();
        }
        private void HienThiDanhSachChiTietHD(DataGridView dgv,List<ChiTietHoaDon> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;
            dgv.Refresh();
        }
        private void cboLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<HangHoa> dsHAng=new List<HangHoa>();
            dsHAng = xlHang.TimHangTheoLoai(cboLoaiHang.Text);
            HienThiDSChiTietHang(dgvChiTietHoaDon,dsHAng);
        }
        private int b = 0;
        private HangHoa hanght=new HangHoa();
        private void dgvChiTietHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                b = e.RowIndex;
                DataGridViewRow r = new DataGridViewRow();
                r = dgvChiTietHoaDon.Rows[b];
                string maHang=r.Cells[0].Value.ToString();
                string tenhang=r.Cells[1].Value.ToString();
                string donvitinh=r.Cells[2].Value.ToString();
                string dongia=r.Cells[3].Value.ToString();
                string loai=r.Cells[4].Value.ToString();
                hanght=xlHang.TimHang(maHang);
                
            }
            catch (Exception ex) { }
        }
        private void btnChon_Click(object sender, EventArgs e)
        {
            try
            {
                HangHoa h = xlHang.TimHang(hanght.MaHang);
                ChiTietHoaDon chitiet=new ChiTietHoaDon(int.Parse(txtSoLuong.Text),h);
                xlHoaDon.ThemChiTietHoaDon(hdtam, chitiet);
                HienThiDanhSachChiTietHD(dgvGio, xlHoaDon.getDSChiTietHoaDon(hdtam));
            }
            catch(Exception err) { }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            XuLyHoaDon.DanhSachChiTietHoaDon = xlHoaDon.getDSChiTietHoaDon(hdtam);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void dgvChiTietHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvGio_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
