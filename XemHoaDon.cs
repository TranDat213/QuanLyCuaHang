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
    public partial class XemHoaDon : Form
    {
        private XuLyHoaDon xulyhoadon;
        public XemHoaDon()
        {
            InitializeComponent();
        }
        private void CaiDat(Label lbl)
        {
            lbl.AutoSize = true;
            lbl.Dock= DockStyle.Fill;
        }
        private void HienThiDanhSachDonHang()
        {
            double tongHD = 0;
            //PnlDanhSachDonHang.Controls.Clear();
            PnlDanhSachDonHang.RowCount=XuLyHoaDon.DanhSachChiTietHoaDon.Count;
            for (int i = 0; i < XuLyHoaDon.DanhSachChiTietHoaDon.Count; i++)
            {
                PnlDanhSachDonHang.RowStyles.Add(new RowStyle(SizeType.Percent, 100 / XuLyHoaDon.DanhSachChiTietHoaDon.Count));
                Label lbMaHang=new Label();
                CaiDat(lbMaHang);
                lbMaHang.Text=XuLyHoaDon.DanhSachChiTietHoaDon[i].MaHang;

                Label lbTenHang = new Label();
                CaiDat(lbTenHang);
                lbTenHang.Text = XuLyHoaDon.DanhSachChiTietHoaDon[i].TenHang;

                Label lbSoLuong = new Label();
                CaiDat(lbSoLuong);
                lbSoLuong.Text = XuLyHoaDon.DanhSachChiTietHoaDon[i].SoLuong.ToString();

                Label lbDonGia = new Label();
                CaiDat(lbDonGia);
                lbDonGia.Text = XuLyHoaDon.DanhSachChiTietHoaDon[i].DonGia.ToString();

                Label lbThanhTien = new Label();
                CaiDat(lbThanhTien);
                lbThanhTien.Text = XuLyHoaDon.DanhSachChiTietHoaDon[i].ThanhTien.ToString();

                PnlDanhSachDonHang.Controls.Add(lbMaHang, 0, i);
                PnlDanhSachDonHang.Controls.Add(lbTenHang, 1, i);
                PnlDanhSachDonHang.Controls.Add(lbSoLuong, 2, i);
                PnlDanhSachDonHang.Controls.Add(lbDonGia, 3, i);
                PnlDanhSachDonHang.Controls.Add(lbThanhTien, 4, i);

                tongHD += double.Parse(lbThanhTien.Text);
            } 
            txtTongHoaDon.Text=tongHD.ToString();
        }
        private void XemHoaDon_Load(object sender, EventArgs e)
        {
            HienThiDanhSachDonHang();
        }
        public void HienThiThonhTinHoaDon(string mahd, DateTime ngayTao, string tennv)
        {
            txtmaHoa.Text= mahd;
            txtNgay.Text= ngayTao.ToString("dd-MM-yyyyy HH:mm:ss");
            txtNV.Text = tennv;
        }
        private void btnInHD_Click(object sender, EventArgs e)
        {
            PnlDanhSachDonHang.Controls.Clear();
            this.Close();
        }
        private void btnQuaylai_Click(object sender, EventArgs e)
        {
            PnlDanhSachDonHang.Controls.Clear();
            this.Close();
        }
        private void txtTongHoaDon_TextChanged(object sender, EventArgs e)
        {

        }

        private void PnlDanhSachDonHang_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
