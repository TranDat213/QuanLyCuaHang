using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class HoaDon
    {
        private string maHoaDon;
        private DateTime ngayTao;
        private NhanVien nv;
        private List<ChiTietHoaDon> chitietHD;

        public HoaDon()
        {
            this.maHoaDon = null;
            this.ngayTao=System.DateTime.Now;
            this.nv = new NhanVien();
           
            this.chitietHD = new List<ChiTietHoaDon> ();
        }
        public HoaDon(string maHoaDon, DateTime ngayTao, NhanVien nv,
            List<ChiTietHoaDon> chitietHD)
        {
            this.maHoaDon = maHoaDon;
            this.ngayTao = ngayTao;
            this.nv = nv;
           
            this.chitietHD = chitietHD;
        }
        public string MaHoaDon
        {
            get { return this.maHoaDon; }
            set { this.maHoaDon = value;}
        }
        public DateTime NgayTao
        {
            get { return this.ngayTao; }
            set { this.ngayTao = value; }
        }
        public string TenNhanVien
        {
            get { return this.nv.TenNV; }
            set { this.nv.TenNV = value; }
        }
        public List<ChiTietHoaDon> ChiTietHD
        {
            get { return this.chitietHD; }
            set { this.chitietHD = value; }
        }
    }
}
