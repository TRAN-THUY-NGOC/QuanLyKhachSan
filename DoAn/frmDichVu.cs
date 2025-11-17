using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using DoAn.Business;
using DoAn; // Dòng này đảm bảo việc sử dụng DataDataContext và các Entity Models

namespace DoAn
{
    public partial class frmDichVu : Form
    {
        // 1. BIẾN LƯU TRỮ TRẠNG THÁI
        private string MaThueHienTai = string.Empty;
        private string MaDichVuDaChon = string.Empty;
        private float DonGiaDichVuDaChon = 0;
        private string TenDichVuDaChon = string.Empty;

        // Khởi tạo Business Layer
        private DichVuBus bus = new DichVuBus();

        public frmDichVu()
        {
            InitializeComponent();
        }

        // =========================================================
        // 2. SỰ KIỆN FORM LOAD VÀ TẢI DỮ LIỆU BAN ĐẦU
        // =========================================================

        private void frmDichVu_Load(object sender, EventArgs e)
        {
            LoadDanhSachPhongDangThue();
            LoadLoaiDichVu();
            nudSoLuong.Minimum = 1;
            nudSoLuong.Value = 1;
        }

        private void LoadDanhSachPhongDangThue()
        {
            try
            {
                var list = bus.GetDanhSachPhongDangThue();

                // FIX LỖI BINDING: Luôn gán DisplayMember và ValueMember TRƯỚC khi gán DataSource
                cbbPhongDangThue.DisplayMember = "TenPhong";
                cbbPhongDangThue.ValueMember = "MaThue";

                cbbPhongDangThue.DataSource = list;

                if (cbbPhongDangThue.Items.Count > 0)
                {
                    cbbPhongDangThue.SelectedIndex = 0;
                    // Gọi tra cứu ngay sau khi load thành công
                    TraCuuThongTinThue();
                }
                else
                {
                    ResetThongTinKhachHang();
                    // Đảm bảo ComboBox hiển thị rỗng nếu không có dữ liệu
                    cbbPhongDangThue.DataSource = null;
                    MessageBox.Show("Hiện không có phòng nào đang có phiếu thuê hoạt động.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách phòng đang thuê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLoaiDichVu()
        {
            try
            {
                var list = bus.GetDanhSachLoaiDichVu();

                // Dùng Entity LoaiDichVu nên tên thuộc tính là MaLoai, TenLoai
                cbbLoaiDichVu.DisplayMember = "TenLoai";
                cbbLoaiDichVu.ValueMember = "MaLoai";

                cbbLoaiDichVu.DataSource = list;

                if (cbbLoaiDichVu.Items.Count > 0)
                {
                    cbbLoaiDichVu.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách loại dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDichVuTheoLoai(string maLoai)
        {
            try
            {
                var list = bus.GetDichVuByLoai(maLoai);
                dgvDichVu.DataSource = list;

                // Reset thông tin dịch vụ đã chọn
                TenDichVuDaChon = string.Empty;
                MaDichVuDaChon = string.Empty;
                DonGiaDichVuDaChon = 0;
                lbDichVuChon.Text = "Dịch vụ đã chọn: (Chưa)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (dgvDichVu.Columns.Contains("LoaiDichVu"))
            {
                // Ẩn cột LoaiDichVu
                dgvDichVu.Columns["LoaiDichVu"].Visible = false;
            }
        }

        private void LoadDichVuDaSuDung(int maThue)
        {
            try
            {
                List<dynamic> list = bus.GetDichVuDaSuDungByMaThue(maThue);
                dgvDichVuDaSuDung.DataSource = list;
                TinhTongTienDichVuLinq(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dịch vụ đã sử dụng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvDichVuDaSuDung.DataSource = null;
                lbTongTienDV.Text = "Tổng Cộng Dịch Vụ: 0 VNĐ";
            }
        }

        // =========================================================
        // 3. LOGIC XỬ LÝ SỰ KIỆN
        // =========================================================

        private void cbbPhongDangThue_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbPhongDangThue.SelectedValue != null)
            {
                TraCuuThongTinThue();
            }
        }

        private void cbbLoaiDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbLoaiDichVu.SelectedValue != null)
            {
                string maLoai = cbbLoaiDichVu.SelectedValue.ToString();
                LoadDichVuTheoLoai(maLoai);
            }
        }

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDichVu.Rows[e.RowIndex];

                // Lấy giá trị từ các cột (DataPropertyName đã định nghĩa trong Designer)
                MaDichVuDaChon = row.Cells["MaDichVu"].Value?.ToString();
                TenDichVuDaChon = row.Cells["TenDichVu"].Value?.ToString();

                if (float.TryParse(row.Cells["DonGia"].Value?.ToString(), out float donGia))
                {
                    DonGiaDichVuDaChon = donGia;
                }
                else
                {
                    DonGiaDichVuDaChon = 0;
                }

                lbDichVuChon.Text = $"Dịch vụ đã chọn: {TenDichVuDaChon} ({DonGiaDichVuDaChon:N0} VNĐ/SL)";
            }
        }

        private void btnThemDichVu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(MaThueHienTai))
            {
                MessageBox.Show("Vui lòng chọn một phòng đang thuê.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(MaDichVuDaChon))
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ từ danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong = (int)nudSoLuong.Value;

            if (!int.TryParse(MaThueHienTai, out int maThueInt))
            {
                MessageBox.Show("Mã thuê không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                bus.ThemSuDungDichVu(maThueInt, MaDichVuDaChon, soLuong);

                MessageBox.Show($"Đã thêm {soLuong}x {TenDichVuDaChon} cho phiếu thuê {MaThueHienTai}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDichVuDaSuDung(maThueInt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaDichVu_Click(object sender, EventArgs e)
        {
            if (dgvDichVuDaSuDung.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng dịch vụ đã sử dụng để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvDichVuDaSuDung.SelectedRows[0];
            // Lấy MaSuDung từ cột ẩn colMaSuDung (DataPropertyName là "MaSuDung")
            object maSuDungValue = row.Cells["colMaSuDung"].Value;

            if (maSuDungValue == null || !int.TryParse(maSuDungValue.ToString(), out int maSuDung))
            {
                MessageBox.Show("Không tìm thấy Mã Sử Dụng Dịch Vụ hợp lệ để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa dịch vụ đã chọn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bus.XoaSuDungDichVu(maSuDung);

                    MessageBox.Show("Đã xóa dịch vụ thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (int.TryParse(MaThueHienTai, out int maThueInt))
                    {
                        LoadDichVuDaSuDung(maThueInt);
                    }
                    else
                    {
                        ResetThongTinKhachHang();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =========================================================
        // 4. HÀM HỖ TRỢ
        // =========================================================

        private void TraCuuThongTinThue()
        {
            if (cbbPhongDangThue.SelectedValue == null)
            {
                ResetThongTinKhachHang();
                return;
            }

            string maPhong = cbbPhongDangThue.SelectedValue.ToString();

            try
            {
                var thuePhong = bus.GetThuePhongDangHoatDongByMaPhong(maPhong);

                if (thuePhong != null)
                {
                    // Truy cập TenKhachHang qua Association
                    // Đảm bảo thuộc tính KhachHang và TenKhachHang tồn tại trong DBML
                    string tenKhachHang = thuePhong.KhachHang?.TenKhachHang ?? "(Không rõ)";

                    MaThueHienTai = thuePhong.MaThue.ToString();

                    lbKhachHang.Text = $"Khách Hàng Đang Thuê: {tenKhachHang}";
                    lbMaThue.Text = $"Mã Thuê: {MaThueHienTai}";

                    LoadDichVuDaSuDung(thuePhong.MaThue);
                }
                else
                {
                    ResetThongTinKhachHang();
                }
            }
            catch (Exception ex)
            {
                ResetThongTinKhachHang();
                MessageBox.Show("Lỗi khi tra cứu thông tin thuê phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetThongTinKhachHang()
        {
            MaThueHienTai = string.Empty;
            lbKhachHang.Text = "Khách Hàng Đang Thuê: (Trống)";
            lbMaThue.Text = "Mã Thuê: (Chưa)";
            dgvDichVuDaSuDung.DataSource = null;
            lbTongTienDV.Text = "Tổng Cộng Dịch Vụ: 0 VNĐ";
        }

        private void TinhTongTienDichVuLinq(List<dynamic> list)
        {
            if (list == null || list.Count == 0)
            {
                lbTongTienDV.Text = "Tổng Cộng Dịch Vụ: 0 VNĐ";
                return;
            }

            // Tính tổng bằng LINQ 
            double tongTien = list.Sum(item => (double)item.ThanhTien);

            lbTongTienDV.Text = $"Tổng Cộng Dịch Vụ: {tongTien:N0} VNĐ";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}