using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class XuLyNhanVien
    {
        private List<NhanVien> dsNhanVien;
       public XuLyNhanVien()
        {
            TruyCapDuLieu dl = TruyCapDuLieu.khoiTao();
            dsNhanVien=dl.getDsNhanVien();
        }
        public List<NhanVien> getdsNhanVien()
        {
            return dsNhanVien;
        } 
        public void ThemNV(NhanVien nv)
        {
            if (KTMaTrung(nv.MaNV))
            {
                MessageBox.Show("Mã bị trùng", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                dsNhanVien.Add(nv);
            }
        }
        public bool KTMaTrung(string ma)
        {
            foreach (NhanVien n in dsNhanVien)
            {
                if(n.MaNV.Equals(ma))
                    { return true; }
            }
            return false;
        }
        public bool XoaNV(int v)
        {
            this.dsNhanVien.RemoveAt(v);
            return true;
        }
        public bool SuaNV(int vt,NhanVien nv)
        {
            this.dsNhanVien[vt] = nv;
            return true;
        }
        public NhanVien TimMa(string ma)
        {
            NhanVien nhanVien = new NhanVien();
            foreach (NhanVien n in dsNhanVien)
            {
                if (n.MaNV.Equals(ma))
                {
                    nhanVien = n;
                    break;
                }
            }
            return nhanVien;
        }
        public List<NhanVien> TimMaNV(string ma)
        {
            List<NhanVien> dskq = new List<NhanVien>();
            foreach (NhanVien n in dsNhanVien)
            {
                if (n.MaNV.Equals(ma))
                {
                    dskq.Add(n);
                }
            }
            return dskq;
        }
    }
}
