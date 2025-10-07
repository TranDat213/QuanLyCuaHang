using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class XuLyLoaiHang
    {
        private List<LoaiHang> _dsLoaiHang;
        public XuLyLoaiHang()
        {
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            _dsLoaiHang = duLieu.getDSLoaiHang();
        }
        public List<LoaiHang> getDSLoaiHang()
        {
           return _dsLoaiHang;
        }
        public bool KTMaTrungg(string ma)
        {
            foreach (LoaiHang loai in _dsLoaiHang)
            {
                if (loai.MaLoai.Equals(ma))
                    return true;
            }
            return false;
        }
        public void ThemLoai(LoaiHang loai)
        {
            if (KTMaTrungg(loai.MaLoai))
            {
                MessageBox.Show("Mã bị trùng", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                _dsLoaiHang.Add(loai);
                 }
        }
        public bool SuaLoaiHang(int vitri, LoaiHang l)
        {
            this._dsLoaiHang[vitri] = l;
            return true;
        }
        public bool XoaLoaiHang(int vt)
        {
            this._dsLoaiHang.RemoveAt(vt);
            return true;
        }
        public LoaiHang TimLoaiHang(string ma)
        {
            LoaiHang l=new LoaiHang();
            foreach (LoaiHang loa in _dsLoaiHang)
            {
                if (loa.MaLoai.Equals(ma))
                {
                    l = loa;
                    break;
                }
            }
            return l;
        }
    }
}
