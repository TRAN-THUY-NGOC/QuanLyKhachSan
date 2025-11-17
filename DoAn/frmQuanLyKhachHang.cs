using System;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmQuanLyKhachHang : Form
    {
        private DataDataContext db = new DataDataContext();
        private int selectedKhachHangId = -1;

        public frmQuanLyKhachHang()
        {
            InitializeComponent();
        }

        private void frmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            LoadKhachHang();
            dgvDanhSachKhachHang.ReadOnly = true;
        }

        private void LoadKhachHang()
        {
            var ds = from kh in db.KhachHangs
                     select new
                     {
                         kh.MaKhachHang,
                         kh.TenKhachHang,
                         kh.CMND,
                         kh.DiaChi,
                         kh.SoDienThoai
                     };

            dgvDanhSachKhachHang.DataSource = ds.ToList();
        }

        private void dgvDanhSachKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvDanhSachKhachHang.Rows.Count)
                {
                    var row = dgvDanhSachKhachHang.Rows[e.RowIndex];
                    selectedKhachHangId = Convert.ToInt32(row.Cells["MaKhachHang"].Value);
                    txtHoTen.Text = row.Cells["TenKhachHang"].Value.ToString();
                    txtSoCMND.Text = row.Cells["CMND"].Value.ToString();
                    txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                    txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();
                }
            }
            catch
            {
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtSoCMND.Text))
                {
                    string cmnd = txtSoCMND.Text.Trim();
                    var ds = from kh in db.KhachHangs
                             where kh.CMND == cmnd
                             select kh;

                    if (!ds.Any())
                        throw new Exception("Không tìm thấy khách hàng!");

                    dgvDanhSachKhachHang.DataSource = ds.Select(kh => new
                    {
                        kh.MaKhachHang,
                        kh.TenKhachHang,
                        kh.CMND,
                        kh.DiaChi,
                        kh.SoDienThoai
                    }).ToList();

                    // Hiển thị chi tiết khách hàng đầu tiên
                    var khach = ds.First();
                    txtHoTen.Text = khach.TenKhachHang;
                    txtDiaChi.Text = khach.DiaChi;
                    txtSoDienThoai.Text = khach.SoDienThoai;
                    selectedKhachHangId = khach.MaKhachHang;
                }
                else
                {
                    throw new Exception("Chưa nhập số CMND!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtSoCMND.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
            selectedKhachHangId = -1;
            LoadKhachHang();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedKhachHangId == -1)
                    throw new Exception("Vui lòng chọn khách hàng!");

                var kh = db.KhachHangs.SingleOrDefault(k => k.MaKhachHang == selectedKhachHangId);
                if (kh != null)
                {
                    if (string.IsNullOrWhiteSpace(txtHoTen.Text)) throw new Exception("Họ Tên không được để trống!");
                    if (string.IsNullOrWhiteSpace(txtSoCMND.Text)) throw new Exception("Số CMND không được để trống!");
                    if (string.IsNullOrWhiteSpace(txtDiaChi.Text)) throw new Exception("Địa Chỉ không được để trống!");
                    if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text)) throw new Exception("Số Điện Thoại không được để trống!");

                    DialogResult result = MessageBox.Show("Bạn có chắc chắn sửa không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        kh.TenKhachHang = txtHoTen.Text.Trim();
                        kh.CMND = txtSoCMND.Text.Trim();
                        kh.DiaChi = txtDiaChi.Text.Trim();
                        kh.SoDienThoai = txtSoDienThoai.Text.Trim();
                        db.SubmitChanges();

                        LoadKhachHang();
                        btnClear.PerformClick();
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
                if (selectedKhachHangId == -1)
                    throw new Exception("Vui lòng chọn khách hàng!");

                var kh = db.KhachHangs.SingleOrDefault(k => k.MaKhachHang == selectedKhachHangId);
                if (kh != null)
                {
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        // Xóa dữ liệu liên quan trước
                        var thuePhongs = db.ThuePhongs.Where(t => t.MaKhachHang == selectedKhachHangId);
                        db.ThuePhongs.DeleteAllOnSubmit(thuePhongs);

                        var suDungDvs = db.SuDungDichVus.Where(s => s.MaKhachHang == selectedKhachHangId);
                        db.SuDungDichVus.DeleteAllOnSubmit(suDungDvs);

                        // Xóa khách hàng
                        db.KhachHangs.DeleteOnSubmit(kh);
                        db.SubmitChanges();

                        LoadKhachHang();
                        btnClear.PerformClick();
                        MessageBox.Show("Xóa thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
