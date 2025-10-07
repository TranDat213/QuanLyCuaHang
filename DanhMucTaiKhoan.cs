using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class DanhMucTaiKhoan
    {
        private List<DangNhap> dsTaikhoan;
        private static DanhMucTaiKhoan instance;
        public DanhMucTaiKhoan()
        {
            this.dsTaikhoan = new List<DangNhap>();
            InitializeDangNhap();
        }
        public DanhMucTaiKhoan(List<DangNhap> dsTaikhoan)
        {
            this.dsTaikhoan = dsTaikhoan;
            InitializeDangNhap();
        }
        public static DanhMucTaiKhoan Instance
        {
            get
            {
                if(instance == null)
                {
                    instance = new DanhMucTaiKhoan();
                }
                return instance;
            }
        }
        public List<DangNhap> DSTaiKhoan
        {
            get => this.dsTaikhoan;
            set => this.dsTaikhoan = value;
        }
        //tạo một số tài khoản mẫu
        private void InitializeDangNhap()
        {
            dsTaikhoan.Add(new DangNhap("dat2003", "12345","User"));
            dsTaikhoan.Add(new DangNhap("datdeptrai", "12345", "User"));
            dsTaikhoan.Add(new DangNhap("trithuc","2004", "User"));
            dsTaikhoan.Add(new DangNhap ("admin","admin","Admin"));
            dsTaikhoan.Add(new DangNhap("user", "user", "User"));
        }
    }
    
}
