using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDonDatHangOnline
{
    public partial class Màn_Hình_Chính : Form
    {
        public Màn_Hình_Chính()
        {
            InitializeComponent();
        }
        private void quảnLýKhoHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FormKho f = new FormKho();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            catch(Exception err) { }
        }
        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            FormDangNhap f = new FormDangNhap();
            f.ResetMatKhau();
            f.ShowDialog();
        }
        private void Màn_Hình_Chính_Load(object sender, EventArgs e)
        {
            ptBMainForm.Image = Image.FromFile("../../hinh/shop.jpg");
        }
        private void lưuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool luu = TruyCapDuLieu.ghiFile("FileOrders.dat");
            if (luu == true)
            {
                MessageBox.Show("Đã lưu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Lỗi khi lưu","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        private void quảnLýLoạiHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                QuanLyLoaiHang f = new QuanLyLoaiHang();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            catch (Exception err) { }
        }
        private void quảnLýHàngHóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                QHangHoa f = new QHangHoa();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            catch (Exception err) { }
        }
        private void chiTietHoaDonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               fQHoaDon f = new fQHoaDon();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            catch (Exception err) { }
        }
        private void quảnLýKhánhHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                fQLNhanVien f = new fQLNhanVien();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            catch (Exception err) { }
        }

        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
