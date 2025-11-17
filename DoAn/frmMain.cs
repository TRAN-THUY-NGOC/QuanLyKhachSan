using System;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmMain : Form
    {
        // Thông tin nhân viên hiện tại
        private string manhanvien = "";
        private string tennhanvien = "";
        private string diachi = "";
        private string sodienthoai = "";
        private string chucvu = "";

        // DataContext LINQ to SQL
        private DataDataContext db = new DataDataContext();

        public frmMain(NhanVien user)
        {
            InitializeComponent();

            // Nếu có user đăng nhập, gán thông tin
            if (user != null)
            {
                this.manhanvien = user.MaNhanVien;
                this.tennhanvien = user.TenNhanVien;
                this.diachi = user.DiaChi;
                this.sodienthoai = user.SoDienThoai;
                this.chucvu = user.ChucVu;
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Khi load form, chưa đăng nhập
            SetControlByRole(chucvu);
        }

        /// <summary>
        /// Bật/Tắt quyền truy cập theo vai trò (chức vụ)
        /// </summary>
        /// <param name="role"></param>
        private void SetControlByRole(string role)
        {
            // Ẩn tất cả mặc định
            DangNhapToolStripMenuItem.Enabled = true;
            DangXuatToolStripMenuItem.Enabled = false;
            DoiMatKhauToolStripMenuItem.Enabled = false;
            QuanLyDichVuToolStripMenuItem.Enabled = false;
            QuanLyHoaDonToolStripMenuItem.Enabled = false;
            QuanLyLoaiPhongToolStripMenuItem.Enabled = false;
            QuanLyKhachHangToolStripMenuItem.Enabled = false;
            QuanLyNhanVienToolStripMenuItem.Enabled = false;
            QuanLyPhongToolStripMenuItem.Enabled = false;
            doanhThuToolStripMenuItem.Enabled = false;

            btnDangKyPhong.Enabled = false;
            btnThuePhong.Enabled = false;
            btnDichVu.Enabled = false;
            btnThanhToan.Enabled = false;

            if (string.IsNullOrEmpty(role))
                return;

            // Nếu đã đăng nhập
            DangNhapToolStripMenuItem.Enabled = false;
            DangXuatToolStripMenuItem.Enabled = true;
            DoiMatKhauToolStripMenuItem.Enabled = true;

            // Phân quyền theo chức vụ
            switch (role)
            {
                case "Lễ tân":
                    btnDangKyPhong.Enabled = true;
                    btnThuePhong.Enabled = true;
                    btnDichVu.Enabled = true;
                    btnThanhToan.Enabled = true;
                    break;
                case "Quản lý dịch vụ":
                    QuanLyDichVuToolStripMenuItem.Enabled = true;
                    break;
                case "Quản lý khách hàng":
                    QuanLyKhachHangToolStripMenuItem.Enabled = true;
                    break;
                case "Quản lý nhân viên":
                    QuanLyNhanVienToolStripMenuItem.Enabled = true;
                    break;
                case "Quản lý phòng":
                    QuanLyLoaiPhongToolStripMenuItem.Enabled = true;
                    QuanLyPhongToolStripMenuItem.Enabled = true;
                    break;
                case "Kế toán":
                    QuanLyHoaDonToolStripMenuItem.Enabled = true;
                    doanhThuToolStripMenuItem.Enabled = true;
                    btnThanhToan.Enabled = true;
                    break;
                case "Admin":
                    QuanLyDichVuToolStripMenuItem.Enabled = true;
                    QuanLyHoaDonToolStripMenuItem.Enabled = true;
                    QuanLyLoaiPhongToolStripMenuItem.Enabled = true;
                    QuanLyKhachHangToolStripMenuItem.Enabled = true;
                    QuanLyNhanVienToolStripMenuItem.Enabled = true;
                    QuanLyPhongToolStripMenuItem.Enabled = true;
                    doanhThuToolStripMenuItem.Enabled = true;
                    btnDangKyPhong.Enabled = true;
                    btnThuePhong.Enabled = true;
                    btnDichVu.Enabled = true;
                    btnThanhToan.Enabled = true;
                    break;
            }
        }

        /// <summary>
        /// Mở form đăng nhập
        /// </summary>
        private void DangNhapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDangNhap frm = new frmDangNhap();
            this.Visible = false;
            frm.ShowDialog();

            // Lấy mã nhân viên sau khi đăng nhập thành công
            if (!string.IsNullOrEmpty(frm.LoginMaNhanVien))
            {
                var user = db.NhanViens.SingleOrDefault(x => x.MaNhanVien == frm.LoginMaNhanVien);
                if (user != null)
                {
                    manhanvien = user.MaNhanVien;
                    tennhanvien = user.TenNhanVien;
                    diachi = user.DiaChi;
                    sodienthoai = user.SoDienThoai;
                    chucvu = user.ChucVu;

                    SetControlByRole(chucvu);
                    this.Visible = true;
                }
            }
            
        }

        /// <summary>
        /// Đăng xuất
        /// </summary>
        private void DangXuatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Hide(); // Ẩn form hiện tại

                frmDangNhap login = new frmDangNhap();
                login.ShowDialog(); // Chờ đăng nhập xong

                // Nếu đăng nhập lại OK
                if (!string.IsNullOrEmpty(login.LoginMaNhanVien))
                {
                    var user = db.NhanViens.SingleOrDefault(x => x.MaNhanVien == login.LoginMaNhanVien);
                    if (user != null)
                    {
                        manhanvien = user.MaNhanVien;
                        tennhanvien = user.TenNhanVien;
                        diachi = user.DiaChi;
                        sodienthoai = user.SoDienThoai;
                        chucvu = user.ChucVu;
                        SetControlByRole(chucvu);
                        this.Show();
                    }
                }
                else
                {
                    // Người dùng tắt form login => thoát chương trình
                    Application.Exit();
                }
            }
        }



        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        private void DoiMatKhauToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(manhanvien))
            {
                frmDoiMatKhau frm = new frmDoiMatKhau(manhanvien);
                frm.ShowDialog();
            }
        }

        /// <summary>
        /// Các nút chức năng
        /// </summary>
        private void btnDangKyPhong_Click(object sender, EventArgs e)
        {
            frmDangKyPhong frm = new frmDangKyPhong();
            frm.ShowDialog();
        }

        private void btnThuePhong_Click(object sender, EventArgs e)
        {
            frmThuePhong frm = new frmThuePhong();
            frm.ShowDialog();
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            frmDichVu frm = new frmDichVu();
            frm.ShowDialog();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(manhanvien))
            {
                NhanVien user = db.NhanViens.SingleOrDefault(x => x.MaNhanVien == manhanvien);
                frmThanhToan frm = new frmThanhToan(user);
                frm.ShowDialog();
            }
        }

        /// <summary>
        /// Menu quản lý
        /// </summary>
        private void QuanLyKhachHangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyKhachHang frm = new frmQuanLyKhachHang();
            frm.ShowDialog();
        }

        private void QuanLyNhanVienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyNhanVien frm = new frmQuanLyNhanVien();
            frm.ShowDialog();
        }

        private void QuanLyPhongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyPhong frm = new frmQuanLyPhong();
            frm.ShowDialog();
        }

        private void QuanLyLoaiPhongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyLoaiPhong frm = new frmQuanLyLoaiPhong();
            frm.ShowDialog();
        }

        private void QuanLyDichVuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyDichVu frm = new frmQuanLyDichVu();
            frm.ShowDialog();
        }

        private void QuanLyHoaDonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyHoaDon frm = new frmQuanLyHoaDon();
            frm.ShowDialog();
        }

        private void doanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDoanhThu frm = new frmDoanhThu();
            frm.ShowDialog();
        }

        /// <summary>
        /// Nút thoát
        /// </summary>
        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        /// <summary>
        /// Trợ giúp
        /// </summary>
        private void TroGiupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTroGiup frm = new frmTroGiup();
            frm.ShowDialog();
        }

        /// <summary>
        /// Nút đăng nhập nhanh
        /// </summary>
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            DangNhapToolStripMenuItem_Click(sender, e);
        }
    }
}
