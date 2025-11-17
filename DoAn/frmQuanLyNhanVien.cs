using System;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmQuanLyNhanVien : Form
    {
        private DataDataContext db = new DataDataContext();
        private string selectedMaNV = "";

        public frmQuanLyNhanVien()
        {
            InitializeComponent();
        }

        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            cbbChucVu.SelectedIndex = 0;
            dgvNhanVien.ReadOnly = true;
        }

        private void LoadNhanVien()
        {
            var ds = from nv in db.NhanViens
                     join acc in db.Accounts on nv.MaNhanVien equals acc.MaNhanVien
                     select new
                     {
                         nv.MaNhanVien,
                         nv.TenNhanVien,
                         nv.NgaySinh,
                         nv.GioiTinh,
                         nv.DiaChi,
                         nv.SoDienThoai,
                         nv.ChucVu,
                         acc.TaiKhoan,
                         acc.MatKhau
                     };

            dgvNhanVien.DataSource = ds.ToList();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvNhanVien.Rows.Count)
                {
                    var row = dgvNhanVien.Rows[e.RowIndex];
                    selectedMaNV = row.Cells["MaNhanVien"].Value.ToString();
                    txtMaNhanVien.Text = selectedMaNV;
                    txtHoVaTen.Text = row.Cells["TenNhanVien"].Value.ToString();
                    txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                    txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();
                    txtTaiKhoan.Text = row.Cells["TaiKhoan"].Value.ToString();
                    txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
                    cbbChucVu.Text = row.Cells["ChucVu"].Value.ToString();
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                    string gt = row.Cells["GioiTinh"].Value.ToString();
                    rdbtnNam.Checked = gt == "Nam";
                    rdbtnNu.Checked = gt == "Nu" || gt == "Nữ";
                    txtMaNhanVien.ReadOnly = true;
                }
            }
            catch { }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtMaNhanVien.Clear();
            txtHoVaTen.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
            txtTaiKhoan.Clear();
            txtMatKhau.Clear();
            cbbChucVu.SelectedIndex = 0;
            rdbtnNam.Checked = true;
            dtpNgaySinh.Value = DateTime.Today;
            selectedMaNV = "";
            txtMaNhanVien.ReadOnly = false;
            LoadNhanVien();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text)) throw new Exception("Mã nhân viên trống!");
                if (string.IsNullOrWhiteSpace(txtHoVaTen.Text)) throw new Exception("Họ tên trống!");
                if (string.IsNullOrWhiteSpace(txtDiaChi.Text)) throw new Exception("Địa chỉ trống!");
                if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text)) throw new Exception("Số điện thoại trống!");
                if (string.IsNullOrWhiteSpace(txtTaiKhoan.Text)) throw new Exception("Tài khoản trống!");
                if (string.IsNullOrWhiteSpace(txtMatKhau.Text)) throw new Exception("Mật khẩu trống!");

                string gioiTinh = rdbtnNam.Checked ? "Nam" : "Nu";

                var nv = new NhanVien
                {
                    MaNhanVien = txtMaNhanVien.Text.Trim(),
                    TenNhanVien = txtHoVaTen.Text.Trim(),
                    GioiTinh = gioiTinh,
                    NgaySinh = dtpNgaySinh.Value,
                    DiaChi = txtDiaChi.Text.Trim(),
                    SoDienThoai = txtSoDienThoai.Text.Trim(),
                    ChucVu = cbbChucVu.Text.Trim()
                };

                var acc = new Account
                {
                    MaNhanVien = txtMaNhanVien.Text.Trim(),
                    TaiKhoan = txtTaiKhoan.Text.Trim(),
                    MatKhau = txtMatKhau.Text.Trim()
                };

                db.NhanViens.InsertOnSubmit(nv);
                db.Accounts.InsertOnSubmit(acc);
                db.SubmitChanges();

                LoadNhanVien();
                ClearForm();
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(selectedMaNV)) throw new Exception("Vui lòng chọn nhân viên!");

                var nv = db.NhanViens.SingleOrDefault(n => n.MaNhanVien == selectedMaNV);
                var acc = db.Accounts.SingleOrDefault(a => a.MaNhanVien == selectedMaNV);

                if (nv != null && acc != null)
                {
                    string gioiTinh = rdbtnNam.Checked ? "Nam" : "Nu";

                    DialogResult result = MessageBox.Show("Bạn có chắc chắn sửa không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        nv.TenNhanVien = txtHoVaTen.Text.Trim();
                        nv.GioiTinh = gioiTinh;
                        nv.NgaySinh = dtpNgaySinh.Value;
                        nv.DiaChi = txtDiaChi.Text.Trim();
                        nv.SoDienThoai = txtSoDienThoai.Text.Trim();
                        nv.ChucVu = cbbChucVu.Text.Trim();

                        acc.TaiKhoan = txtTaiKhoan.Text.Trim();
                        acc.MatKhau = txtMatKhau.Text.Trim();

                        db.SubmitChanges();
                        LoadNhanVien();
                        ClearForm();
                        MessageBox.Show("Sửa thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(selectedMaNV)) throw new Exception("Vui lòng chọn nhân viên!");

                var nv = db.NhanViens.SingleOrDefault(n => n.MaNhanVien == selectedMaNV);
                var acc = db.Accounts.SingleOrDefault(a => a.MaNhanVien == selectedMaNV);

                if (nv != null && acc != null)
                {
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        db.Accounts.DeleteOnSubmit(acc);
                        db.NhanViens.DeleteOnSubmit(nv);
                        db.SubmitChanges();
                        LoadNhanVien();
                        ClearForm();
                        MessageBox.Show("Xóa thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tenNV = txtTenNhanVien.Text.Trim();
                if (!string.IsNullOrEmpty(tenNV))
                {
                    var ds = from nv in db.NhanViens
                             join acc in db.Accounts on nv.MaNhanVien equals acc.MaNhanVien
                             where nv.TenNhanVien == tenNV
                             select new
                             {
                                 nv.MaNhanVien,
                                 nv.TenNhanVien,
                                 nv.NgaySinh,
                                 nv.GioiTinh,
                                 nv.DiaChi,
                                 nv.SoDienThoai,
                                 nv.ChucVu,
                                 acc.TaiKhoan,
                                 acc.MatKhau
                             };
                    dgvNhanVien.DataSource = ds.ToList();
                }
                else
                {
                    LoadNhanVien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnALL_Click(object sender, EventArgs e)
        {
            LoadNhanVien();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
