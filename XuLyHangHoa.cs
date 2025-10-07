using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class XuLyHangHoa
    {
        private List<HangHoa> dsHangHoa;
        private List<LoaiHang> dsLoai;
        private List<KhoHang> dsKhoHang;
        public XuLyHangHoa()
        {
            dsHangHoa = new List<HangHoa>();
            TruyCapDuLieu info = TruyCapDuLieu.khoiTao();
            this.dsHangHoa = info.getDSHangHoa();
            this.dsLoai = info.getDSLoaiHang();
            this.dsKhoHang = info.getDSKhoHang();
        }
        public List<HangHoa> getDShangHoa()
        {
            return dsHangHoa;
        }
        public List<LoaiHang> getDSLoaiHang()
        {
            return dsLoai;
        }
        public List<KhoHang> getDSKhoHang()
        {
            return dsKhoHang;
        }
        public bool KTMAHH(string ma)
        {
            foreach (HangHoa dh in this.dsHangHoa)
            {
                if (dh.MaHang.Equals(ma))
                    return true;
            }
            return false;
        }
        public void ThemHH(HangHoa hh)
        {
            if (KTMAHH(hh.MaHang))
            {
                MessageBox.Show("Mã hàng bị trùng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.dsHangHoa.Add(hh);
        }
        public bool SuaHH(HangHoa hang, int vt)
        {
            this.dsHangHoa[vt] = hang;
            return true;
        }
        public bool XoaHH(int vt)
        {
            this.dsHangHoa.RemoveAt(vt);
            return true;
        }
        public HangHoa TimHang(string ma)
        {
            HangHoa hang = new HangHoa();
            foreach (HangHoa dh in this.dsHangHoa)
            {
                if (dh.MaHang.Equals(ma))
                {
                    hang = dh;
                    break;
                }
            }
            return hang;
        }
        public LoaiHang TimLH(string ten)
        {
            LoaiHang lh = new LoaiHang();
            foreach (LoaiHang l in dsLoai)
            {
                if (l.TenLoai.Equals(ten))
                {
                    lh = l;
                    break;
                }
            }
            return lh;
        }
        public List<HangHoa> TimMaHang(string ma)
        {
            List<HangHoa> dshang = new List<HangHoa>();
            foreach (HangHoa dh in this.dsHangHoa)
            {
                if (dh.MaHang.Equals(ma))
                {
                    dshang.Add(dh);
                }
            }
            return dshang;
        }
        public KhoHang TimKhohang(string ten)
        {
            KhoHang cua = new KhoHang();
            foreach (KhoHang c in dsKhoHang)
            {
                if (c.TenKho.Equals(ten))
                {
                    cua = c;
                    break;
                }
            }
            return cua;
        }
        public List<HangHoa> TimHangTheoLoai(string loai)
        {
            List<HangHoa> listhang = new List<HangHoa>();
            foreach (HangHoa h in this.dsHangHoa)
            {
                if (h.TenLoaiHang.Equals(loai))
                { listhang.Add(h); }
            }
            return listhang;
        }
        public List<HangHoa> TimHangTheoKho(string kho)
        {
            List<HangHoa> listhang = new List<HangHoa>();
            foreach (HangHoa h in this.dsHangHoa)
            {
                if (h.TenKhoHang.Equals(kho))
                { listhang.Add(h); }
            }
            return listhang;
        }
    }
}
