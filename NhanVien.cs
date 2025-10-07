using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class NhanVien
    {
        private string maNV;
        private string tenNV;
        private string sdt;
        private string diaChi;
        private string cccd;
        private DateTime ngayBDLam;
        public NhanVien()
        {
            this.maNV = null;
            this.tenNV = null;
            this.sdt = null;
            this.diaChi = null;
            this.cccd = null;
            this.ngayBDLam = System.DateTime.Now;
           

        }
        public NhanVien(string maNV, string tenNV, string sdt, string diaChi,
            string cccd, DateTime ngaySinh)
        {
            this.maNV = maNV;
            this.tenNV = tenNV;
            this.sdt = sdt;
            this.diaChi = diaChi;
            this.cccd = cccd;
            this.ngayBDLam = ngaySinh;
           
        }
        public string MaNV
        {
            get { return this.maNV; }
            set { this.maNV = value; }
        }
        public string TenNV
        {
            get { return this.tenNV; }
            set { this.tenNV = value; }
        }
        public string DienThoai
        {
            get { return this.sdt; }
            set {
                if (value.Length <= 10)
                {
                    this.sdt = value;
                }
                else
                {
                    throw new ArgumentException("Số điện thoại không được quá 10 ký tự.");
                }
            }
        }
        public string DiaChiNV
        {
            get { return this.diaChi; }
            set { this.diaChi = value; }
        }
        public string CCCD
        {
            get {
                return this.cccd; }
            set {
                if (value.Length <= 10)
                {
                    this.cccd = value;
                }
                else
                {
                    throw new ArgumentException("Số cccd không được quá 12 ký tự.");
                }
            }
        }
        public DateTime NgayBDLam
        {
            get { return this.ngayBDLam; }
            set { this.ngayBDLam = value; }
        }
       
    }
}
