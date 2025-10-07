using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class HangHoa
    {
        private string maHang;
        private string tenHang;
        private string donViTinh;
        private double donGia;
        private LoaiHang loai;
        private KhoHang khoHang;

        public HangHoa()
        {

        }
        public HangHoa(string maHang, string tenHang, string donViTinh, double donGia,
            LoaiHang loai, KhoHang khoHang)
        {
            this.maHang = maHang;
            this.tenHang = tenHang;
            this.donViTinh = donViTinh;
            this.donGia = donGia;
            this.loai = loai;
            this.khoHang = khoHang;
        }
        public string MaHang
        {
            get { return this.maHang; }
            set { this.maHang = value; }
        }
        public string TenHang
        {
            get { return this.tenHang; }
            set { this.tenHang = value; }
        }
        public string DonViTinh
        {
            get { return this.donViTinh; }
            set { this.donViTinh = value; }
        }
        public double DonGia
        {
            get { return this.donGia; }
            set { this.donGia = value; }
        }
        public string TenLoaiHang
        {
            get { return this.loai.TenLoai; }
            set { this.loai.TenLoai = value; }
        }
        public string TenKhoHang
        {
            get { return this.khoHang.TenKho; }
            set { this.khoHang.TenKho = value; }
        }
    }
}
