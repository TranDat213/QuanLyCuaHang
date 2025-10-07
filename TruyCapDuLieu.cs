using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    internal class TruyCapDuLieu
    {
        private static TruyCapDuLieu instance =null;
        private List<KhoHang> dsKhoHang;
       
        private List<NhanVien> dsNhanVien;
        private List<LoaiHang> dsLoaiHang;
        private List<HangHoa> dsHangHoa;
        private List<ChiTietHoaDon> dsChiTietHoaDon;
        private List<HoaDon> dsHoaDon;

        private TruyCapDuLieu()
        {
            dsKhoHang = new List<KhoHang>();
            
            dsNhanVien =new List<NhanVien>();
            dsLoaiHang=new List<LoaiHang>();
            dsHangHoa=new List<HangHoa>();
            dsHoaDon=new List<HoaDon>();
            dsChiTietHoaDon = new List<ChiTietHoaDon>();
        }
        public static TruyCapDuLieu khoiTao()
        {
            if(instance == null)
            {
                instance =new TruyCapDuLieu();
            }
            return instance;
        }
        public List<KhoHang> getDSKhoHang()
        {
            return dsKhoHang;
        }
        public List<NhanVien> getDsNhanVien()
        {
            return dsNhanVien;
        }
        public List<LoaiHang> getDSLoaiHang()
        {
            return dsLoaiHang;
        }
        public List<HangHoa> getDSHangHoa()
        { return dsHangHoa; }
        public List<ChiTietHoaDon> getDSChiTietHoaDon()
        {
            return dsChiTietHoaDon;
        }
        public List<HoaDon> getDSHoaDon()
        {
            return dsHoaDon;
        }
        public static bool docFile(string tenFile)
        {
            try
            {
                FileStream fs = new FileStream(tenFile, FileMode.Open);
                BinaryFormatter bf = new BinaryFormatter();
                instance = (TruyCapDuLieu)bf.Deserialize(fs);
                fs.Close();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }
        public static bool ghiFile(string tenFile)
        {
            try
            {
                FileStream fs = new FileStream(tenFile, FileMode.Create);
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, instance);
                fs.Close();
                return true;
            }
            catch (Exception err)
            {
                return false;
            }
        }
    }
}
