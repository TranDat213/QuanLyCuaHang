using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDonDatHangOnline
{
    [Serializable]
    public class KhoHang
    {
        private string maKho;
        private string tenKho;
        private string diaChi;

        public KhoHang()
        {
            this.maKho = null;
            this.tenKho = null;
            this.diaChi = null;
        }
        public KhoHang(string maKho, string tenKho, string diaChi)
        {
            this.maKho = maKho;
            this.tenKho = tenKho;
            this.diaChi = diaChi;
        }
        public string MaKho
        {
            get { return this.maKho; }
            set { this.maKho = value; }
        }
        public string TenKho
        {
            get { return this.tenKho; }
            set { this.tenKho = value; }
        }
        public string DiaChiKho
        {
            get { return this.diaChi; }
            set { this.diaChi = value; }
        }
    }
}
