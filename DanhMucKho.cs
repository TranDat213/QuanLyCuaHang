using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class DanhMucKho
    {
        private List<KhoHang> _dsCuaHang ;
        public DanhMucKho()
        {
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            _dsCuaHang = duLieu.getDSKhoHang();//Lấy ds cửa hàng trong file;
        }
        public List<KhoHang> getDSCuaHang()
        {
            return _dsCuaHang;
        }
        public void ThemKho(KhoHang hang)
        {
            if (TrungMaKhiThem(hang.MaKho))
            {
                MessageBox.Show("Mã bị trùng", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                _dsCuaHang.Add(hang);
            }
        }
        public bool XoaKho(int viTri)
        {
            _dsCuaHang.RemoveAt(viTri);
            return true;
        }
        public bool Sua(KhoHang hang,int v)
        {
            this._dsCuaHang[v] = hang;
            return true;
        }
        public bool TrungMaKhiThem(string maaa)
        {
            foreach (KhoHang khoHang in this._dsCuaHang)
            {
                if (khoHang.MaKho.Equals(maaa))
                    return true;
            }
            return false;
        }
        public KhoHang TimKhoHang(string ma)
        {
            KhoHang cuahang = new KhoHang();
            foreach (KhoHang x in _dsCuaHang)
            {
                if (x.MaKho == ma)
                {
                    cuahang = x;
                    break;
                }
            }
            return cuahang;
        }
        public List<KhoHang> TimMaCuaHang(string maaa)
        {
            List<KhoHang> dsMoi= new List<KhoHang>();
            foreach(KhoHang store in _dsCuaHang)
            {
                if (store.MaKho.Equals(maaa)){
                    dsMoi.Add(store);
                }
            }
            return dsMoi;
        }
    }
}
