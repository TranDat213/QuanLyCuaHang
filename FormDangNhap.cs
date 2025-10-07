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
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
            txtMatKhau.PasswordChar = '*';
        }
        private void FormDangNhap_Load(object sender, EventArgs e)
        {
            ptBDangNhap.Image = Image.FromFile("../../hinh/user.jpg");
            TruyCapDuLieu.docFile("FileOrders.dat");
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tendangNhap = txtTenDangNhap.Text.Trim();
            string matkhau=txtMatKhau.Text.Trim();

            var dsTK = DanhMucTaiKhoan.Instance.DSTaiKhoan;
            var tk=dsTK.FirstOrDefault(a=>a.TenDangNhap==tendangNhap && a.MatKhau==matkhau);

            if (tk != null)
            {
                if (tk.VaiTro == "Admin")
                {
                    Màn_Hình_Chính f = new Màn_Hình_Chính();
                    this.Hide();
                    f.ShowDialog();
                   
                }else if(tk.VaiTro == "User")
                {
                    try
                    {
                        fQHoaDon f = new fQHoaDon();
                        this.Hide();
                        f.ShowDialog();
                    }
                    catch (Exception err) { }
                    
                }
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoạc mật khâu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void ResetMatKhau()
        {
            txtMatKhau.Text= string.Empty;
            txtTenDangNhap.Text= string.Empty;
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
         
        }
    }
}
