using System;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmDangNhap : Form
    {
        // Khởi tạo DataContext kết nối LINQ to SQL
        DataDataContext db = new DataDataContext();

        // Thuộc tính lưu mã nhân viên sau khi đăng nhập thành công
        public string LoginMaNhanVien { get; private set; }

        public frmDangNhap()
        {
            InitializeComponent();
            LoginMaNhanVien = ""; // mặc định rỗng
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
        }

        private void cbHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = cbHienThiMatKhau.Checked ? '\0' : '*';
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string taiKhoan = txtAccount.Text.Trim();
                string matKhau = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // LINQ to SQL: kiểm tra tài khoản
                var userData = (from a in db.Accounts
                                join nv in db.NhanViens on a.MaNhanVien equals nv.MaNhanVien
                                where a.TaiKhoan == taiKhoan && a.MatKhau == matKhau
                                select new
                                {
                                    nv.MaNhanVien,
                                    nv.TenNhanVien,
                                    nv.DiaChi,
                                    nv.SoDienThoai,
                                    nv.ChucVu
                                }).FirstOrDefault();

                if (userData != null)
                {
                    // Gán thông tin nhân viên
                    NhanVien user = new NhanVien
                    {
                        MaNhanVien = userData.MaNhanVien,
                        TenNhanVien = userData.TenNhanVien,
                        DiaChi = userData.DiaChi,
                        SoDienThoai = userData.SoDienThoai,
                        ChucVu = userData.ChucVu
                    };

                    // Lưu mã nhân viên cho frmMain hoặc các form khác sử dụng
                    LoginMaNhanVien = user.MaNhanVien;

                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    frmMain frm = new frmMain(user);
                   this.Hide();
                    frm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng nhập: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtAccount_TextChanged(object sender, EventArgs e)
        {
            // Có thể dùng để kiểm tra realtime sau này
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Hiển thị hình ảnh hoặc icon
        }
    }
}
