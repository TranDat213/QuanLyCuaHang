using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
   internal class DangNhap
    {
        private string tenDangNhap;
        private string matKhau;
        private string vaitro;

        public DangNhap()
        {
            this.tenDangNhap = null;
            this.matKhau = null;
            this.vaitro = null;
        }
        public DangNhap(string tenDangNhap, string matKhau,string vaitro)
        {
            this.tenDangNhap = tenDangNhap;
            this.matKhau = matKhau;
            this.vaitro= vaitro;
        }
        public string TenDangNhap
        {
            get { return this.tenDangNhap; }
            set { this.tenDangNhap = value;}
        }
        public string MatKhau
        {
            get { return this.matKhau; }
            set { this.matKhau = value;}
        }
        public string VaiTro
        {
            get { return this.vaitro; }
            set { this.vaitro = value; }
        }
    }
}
