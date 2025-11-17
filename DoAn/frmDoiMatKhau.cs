using System;
using System.Data.Linq;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmDoiMatKhau : Form
    {
        // LINQ to SQL DataContext
        DataDataContext db = new DataDataContext();
        private string maNhanVien;

        public frmDoiMatKhau(string maNV)
        {
            InitializeComponent();
            this.maNhanVien = maNV;
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            try
            {
                // Lấy tên nhân viên từ bảng NhanVien
                var nv = db.NhanViens.SingleOrDefault(n => n.MaNhanVien == maNhanVien);
                if (nv != null)
                {
                    labelAccount.Text = nv.TenNhanVien;
                }

                // Ẩn ký tự mật khẩu
                txtMatKhauHienTai.PasswordChar = '*';
                txtMatKhauMoi.PasswordChar = '*';
                txtLapLaiMatKhau.PasswordChar = '*';
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            char mask = cbHienThiMatKhau.Checked ? '\0' : '*';
            txtMatKhauHienTai.PasswordChar = mask;
            txtMatKhauMoi.PasswordChar = mask;
            txtLapLaiMatKhau.PasswordChar = mask;
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy tài khoản nhân viên theo mã
                var acc = db.Accounts.SingleOrDefault(a => a.MaNhanVien == maNhanVien);

                if (acc == null)
                {
                    MessageBox.Show("Không tìm thấy tài khoản của nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra mật khẩu hiện tại
                if (txtMatKhauHienTai.Text.Trim() != acc.MatKhau.Trim())
                {
                    MessageBox.Show("Mật khẩu hiện tại không đúng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra rỗng
                if (string.IsNullOrWhiteSpace(txtMatKhauMoi.Text))
                {
                    MessageBox.Show("Mật khẩu mới không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra độ dài mật khẩu
                if (txtMatKhauMoi.Text.Length < 6)
                {
                    MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra nhập lại
                if (txtMatKhauMoi.Text != txtLapLaiMatKhau.Text)
                {
                    MessageBox.Show("Lặp lại mật khẩu không khớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận đổi
                DialogResult dr = MessageBox.Show("Bạn có chắc muốn đổi mật khẩu không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    acc.MatKhau = txtLapLaiMatKhau.Text.Trim();
                    db.SubmitChanges();

                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
