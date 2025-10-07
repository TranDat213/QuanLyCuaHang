using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDonDatHangOnline
{
    internal class XuLyHoaDon
    {
        private List<HoaDon> dsHoaDon;
        private List<HangHoa> dsHangHoa;
        private List<NhanVien> dsNhanVien;
        public XuLyHoaDon()
        {
            dsHoaDon = new List<HoaDon>();
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            this.dsHoaDon=duLieu.getDSHoaDon();
           this.dsNhanVien=duLieu.getDsNhanVien();
            this.dsHangHoa = duLieu.getDSHangHoa();
        }
        public static List<ChiTietHoaDon> DanhSachChiTietHoaDon { get;set; }=new List<ChiTietHoaDon>();
        public List<HoaDon> getDSHoaDon()
        {
            if (dsHoaDon == null)
            {
                dsHoaDon=new List<HoaDon>();
            }
            return dsHoaDon;
        }
        public List<ChiTietHoaDon> getDSChiTietHoaDon(HoaDon hd)
        {
            if (hd.ChiTietHD == null)
            {
                hd.ChiTietHD = new List<ChiTietHoaDon>();
                return hd.ChiTietHD;
            }
            else
            {
                return hd.ChiTietHD;
            }
        }
        public List<HangHoa> getDSHH()
        {
            return dsHangHoa;
        }
       public  List<NhanVien> getDSNhanVien()
        {
            return dsNhanVien;
        }
        public bool KTraTrungmaHD(string ma)
        {
            foreach (HoaDon hd in dsHoaDon) 
            {
                if (hd.MaHoaDon.Equals(ma))
                    return true;
            }
            return false;
        }
        public void ThemHD(HoaDon a)
        {
            if (KTraTrungmaHD(a.MaHoaDon))
            {
                MessageBox.Show("Mã hàng bị trùng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                this.dsHoaDon.Add(a);
            }
        }
        public bool ThemChiTietHoaDon (HoaDon hd,ChiTietHoaDon chitiet)
        {
            hd.ChiTietHD = getDSChiTietHoaDon(hd);
            hd.ChiTietHD.Add(chitiet);
            return true;
        }
       public bool XoaHD(int vt)
        {
            dsHoaDon.RemoveAt(vt);
            return true;
        }
        public bool SuaHD(HoaDon hd,int vt)
        {
            this.dsHoaDon[vt] = hd;
            return true;
        }
        public HoaDon TimHoaDon(string ma)
        {
            HoaDon hoaDon = new HoaDon();
            foreach (HoaDon hd in dsHoaDon)
            {
                if (hd.MaHoaDon.Equals(ma))
                {
                    hoaDon = hd;
                    break;
                }
            }
            return hoaDon;
        }
        public NhanVien TimNV(string ten)
        {
            NhanVien nv=new NhanVien();
            foreach(NhanVien a in dsNhanVien)
            {
                if (a.TenNV.Equals(ten))
                {
                    nv = a;
                    break;
                }
            }
            return nv;
        }
    }
}
