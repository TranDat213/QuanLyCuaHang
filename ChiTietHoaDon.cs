using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class ChiTietHoaDon
    {
        private int soLuong;
        private HangHoa hang;

        public ChiTietHoaDon(int soLuong, HangHoa hang)
        {
            this.soLuong = soLuong;
            this.hang = hang;
        }
        public ChiTietHoaDon()
        {
            this.soLuong = 0; ;
            this.hang = null;
        }
        public string MaHang
        {
            get { return this.hang.MaHang; }
            set { this.hang.MaHang = value; }
        }
        public string TenHang
        {
            get { return this.hang.TenHang;}
            set {  this.hang.TenHang = value;}
        }
        public string DonViTinh
        {
            get { return this.hang.DonViTinh; }
            set { this.hang.DonViTinh = value; }
        }
        public double DonGia
        {
            get { return this.hang.DonGia; }
            set { this.hang.DonGia = value;}
        }
        public int SoLuong
        {
            get { return this.soLuong; }
            set { this.soLuong = value; }
        }
        public double TinhThanhTien()
        {
            return this.SoLuong*DonGia;
        }
        public double ThanhTien
        {
            get { return TinhThanhTien(); }
        }
    }
}
